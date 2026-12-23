using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace SqlAgent.Ssms
{
    /// <summary>
    /// The local AI option: models served by Ollama on this computer, reached through its Anthropic-compatible API.
    /// No Visual Studio or UI types here, so the tests compile this file too.
    /// </summary>
    static class LocalAi
    {
        public const string Url = "http://127.0.0.1:11434"; // shortcut: Ollama's default address only, make it a setting if another server or port is needed
        public const string Suggested = "qwen3:8b";
        const string Prefix = "sql-assistant-";

        // Ollama gives small graphics cards a 4k context and silently drops what does not fit, which would cut off
        // the schema. The API has no per-request setting for it, so each model gets a variant with a larger one.
        const int ContextTokens = 16384;

        static readonly HttpClient Http = new HttpClient { Timeout = Timeout.InfiniteTimeSpan };

        /// <summary>Path of the Ollama app, or null when it is not installed in its usual place.</summary>
        public static string App
        {
            get
            {
                var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "Ollama", "ollama app.exe");
                return File.Exists(path) ? path : null;
            }
        }

        public static async Task<bool> RunningAsync()
        {
            using (var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(3)))
                try { using (var reply = await Http.GetAsync(Url + "/api/version", timeout.Token)) return reply.IsSuccessStatusCode; }
                catch (Exception e) when (e is HttpRequestException || e is OperationCanceledException) { return false; }
        }

        /// <summary>Installed models that can call tools. The others cannot use the database, so they are left out.</summary>
        public static async Task<List<string>> ModelsAsync(CancellationToken ct)
        {
            var usable = new List<string>();
            foreach (var name in Names(await SendAsync(HttpMethod.Get, "/api/tags", null, ct)))
                if (await CanAsync(name, "tools", ct)) usable.Add(name);
            return usable;
        }

        /// <summary>Model names in an /api/tags reply, without our own variants and without models that run in Ollama's cloud.</summary>
        internal static List<string> Names(JObject tags) =>
            (tags["models"] as JArray ?? new JArray())
                .Where(m => string.IsNullOrEmpty((string)m["remote_host"]))
                .Select(m => (string)m["name"])
                .Where(n => n != null && !n.StartsWith(Prefix) && !IsCloud(n))
                .OrderBy(n => n, StringComparer.OrdinalIgnoreCase).ToList();

        /// <summary>Ollama's cloud models would send the data off this computer.</summary>
        internal static bool IsCloud(string name) => Regex.IsMatch(name, "[:-]cloud$", RegexOptions.IgnoreCase);

        /// <summary>Whether the model has a capability such as "tools" or "vision".</summary>
        public static async Task<bool> CanAsync(string model, string capability, CancellationToken ct) =>
            ((await SendAsync(HttpMethod.Post, "/api/show", new JObject { ["model"] = model }, ct))["capabilities"] as JArray)?.Any(c => (string)c == capability) == true;

        /// <summary>Downloads a model, reporting progress as text.</summary>
        public static async Task PullAsync(string model, Action<string> progress, CancellationToken ct)
        {
            using (var request = Request(HttpMethod.Post, "/api/pull", new JObject { ["model"] = model }))
            using (var reply = await Http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, ct))
            using (ct.Register(reply.Dispose)) // .NET Framework cannot cancel a stream read
                try
                {
                    using (var reader = new StreamReader(await reply.Content.ReadAsStreamAsync()))
                    {
                        string line, last = null;
                        while ((line = await reader.ReadLineAsync()) != null)
                        {
                            if (line.Length == 0) continue;
                            var e = JObject.Parse(line);
                            if (e["error"] != null) throw new InvalidOperationException("Ollama could not download " + model + ": " + (string)e["error"]);
                            last = (string)e["status"];
                            progress(Progress(e));
                        }
                        ct.ThrowIfCancellationRequested();
                        if (last != "success") throw new InvalidOperationException("The download stopped before it finished. Try again; it continues where it left off.");
                    }
                }
                catch (Exception e) when (ct.IsCancellationRequested && !(e is OperationCanceledException)) { throw new OperationCanceledException(ct); }
        }

        internal static string Progress(JObject e)
        {
            var total = (long?)e["total"] ?? 0;
            var completed = (long?)e["completed"] ?? 0;
            return total > 0
                ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "Downloading: {0}% of {1:0.0} GB", completed * 100 / total, total / 1e9)
                : "Downloading: " + (string)e["status"];
        }

        /// <summary>Creates (or refreshes) the larger-context variant and returns its name. It shares the original's files.</summary>
        public static async Task<string> PrepareAsync(string model, CancellationToken ct)
        {
            var variant = VariantName(model);
            await SendAsync(HttpMethod.Post, "/api/create", new JObject
            {
                ["model"] = variant, ["from"] = model, ["stream"] = false, ["parameters"] = new JObject { ["num_ctx"] = ContextTokens },
            }, ct);
            return variant;
        }

        /// <summary>The result goes on a command line, so it holds only letters, digits, dots and dashes.</summary>
        internal static string VariantName(string model) => Prefix + Regex.Replace(model.ToLowerInvariant(), "[^a-z0-9.]+", "-").Trim('-', '.');

        static HttpRequestMessage Request(HttpMethod method, string path, JObject body) => new HttpRequestMessage(method, Url + path)
        {
            Content = body == null ? null : new StringContent(body.ToString(Newtonsoft.Json.Formatting.None), Encoding.UTF8, "application/json"),
        };

        static async Task<JObject> SendAsync(HttpMethod method, string path, JObject body, CancellationToken ct)
        {
            try
            {
                using (var request = Request(method, path, body))
                using (var reply = await Http.SendAsync(request, ct))
                {
                    var text = await reply.Content.ReadAsStringAsync();
                    JObject json;
                    try { json = JObject.Parse(text); } catch (Newtonsoft.Json.JsonException) { json = new JObject(); }
                    if (!reply.IsSuccessStatusCode) throw new InvalidOperationException("Ollama reported a problem: " + ((string)json["error"] ?? reply.ReasonPhrase));
                    return json;
                }
            }
            catch (HttpRequestException)
            {
                throw new InvalidOperationException("Ollama is not running, so the local AI cannot answer. Start Ollama, or pick another model at the top.");
            }
        }
    }
}
