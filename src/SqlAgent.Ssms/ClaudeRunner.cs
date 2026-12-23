using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace SqlAgent.Ssms
{
    /// <summary>
    /// Runs one `claude -p` turn per message, streaming its events back. The session continues with --resume.
    /// No Visual Studio types here, so the evaluation suite in test/ drives this exact code.
    /// </summary>
    sealed class ClaudeRunner
    {
        public string SessionId { get; set; }

        /// <summary>Model alias or id for --model; null uses Claude Code's default.</summary>
        public string Model { get; set; }

        /// <summary>Name of an Ollama model on this computer to use instead of Claude; null uses the Claude account.</summary>
        public string LocalModel { get; set; }

        /// <summary>Working folder for the claude process. It must stay the same for --resume to find the session.</summary>
        public string WorkDir { get; set; } = Path.Combine(Path.GetTempPath(), "SqlClaudeAgent");

        public string ServerPath { get; set; } =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SqlClaudeAgent", "SqlAgent.Mcp.exe");

        // Small models lose track of a long system prompt, so the two rules they break most are repeated after the question.
        const string LocalReminder = "\n\n<reminder>If this needs a query: run it with the run_select_query tool before you answer, and compare the rows with the request " +
            "(columns, missing or extra rows, NULLs, zero counts). If something is off, fix the query and run it again. Then reply with the final query in a ```sql block.</reminder>";

        // Ollama silently drops a call to a name that is not in the tool list, and a small model copies the short names from the prompt.
        internal static string FullToolNames(string text) =>
            Regex.Replace(text, @"(?<!\w)(get_schema|run_select_query|check_query|test_query|explain_query|run_write_query)\b", "mcp__sql__$1");

        public static string SystemPrompt
        {
            get
            {
                using (var reader = new StreamReader(typeof(ClaudeRunner).Assembly.GetManifestResourceStream("SqlAgent.Prompt.txt")))
                    return reader.ReadToEnd();
            }
        }

        public async Task RunAsync(string prompt, IReadOnlyList<byte[]> pngImages, string connectionString, Action<JObject> onEvent, CancellationToken ct)
        {
            if (!File.Exists(ServerPath)) throw new FileNotFoundException($"The SQL tool server is not installed at {ServerPath}. Run install.ps1.");

            var dir = WorkDir;
            Directory.CreateDirectory(dir);
            var mcpConfig = Path.Combine(dir, "mcp.json");
            File.WriteAllText(mcpConfig, McpConfig());
            var promptFile = Path.Combine(dir, "system-prompt.txt");
            File.WriteAllText(promptFile, LocalModel != null ? FullToolNames(SystemPrompt) : SystemPrompt);

            // A new conversation starts with the real schema, so Claude never has to guess a name
            // and usually needs no schema lookups. It also proves the connection works before Claude starts.
            if (SessionId == null)
                prompt = "<database_schema>\n" + await SchemaAsync(connectionString, ct) + "</database_schema>\n\n" + prompt;

            if (LocalModel != null) prompt += FullToolNames(LocalReminder);
            var model = Model;
            if (LocalModel != null)
            {
                if (pngImages?.Count > 0 && !await LocalAi.CanAsync(LocalModel, "vision", ct))
                    throw new InvalidOperationException(LocalModel + " cannot read images. Type the question instead, or pick another model at the top.");
                model = await LocalAi.PrepareAsync(LocalModel, ct); // also proves Ollama is running before Claude Code starts
            }

            var start = Hidden(FindClaude(), Arguments(mcpConfig, promptFile, model, SessionId), connectionString);
            if (LocalModel != null) UseLocalModel(start.EnvironmentVariables, model);
            start.RedirectStandardInput = true;
            start.WorkingDirectory = dir;

            using (var process = Process.Start(start))
            using (ct.Register(() => Kill(process)))
            {
                var stderr = process.StandardError.ReadToEndAsync();
                var bytes = new UTF8Encoding(false).GetBytes(UserMessage(prompt, pngImages) + "\n"); // .NET Framework cannot set stdin's encoding, so write UTF-8 bytes
                await process.StandardInput.BaseStream.WriteAsync(bytes, 0, bytes.Length);
                process.StandardInput.Close();

                var sawResult = false;
                string line;
                while ((line = await process.StandardOutput.ReadLineAsync()) != null)
                {
                    if (!line.StartsWith("{")) continue;
                    JObject e;
                    try { e = JObject.Parse(line); } catch (Newtonsoft.Json.JsonException) { continue; }
                    var type = (string)e["type"];
                    if (type == "system" && (string)e["subtype"] == "init")
                    {
                        SessionId = (string)e["session_id"];
                        // Without its tools Claude would answer from imagination. Stop before it can.
                        if (!ToolsConnected(e))
                        {
                            Kill(process);
                            throw new InvalidOperationException("The SQL tool server did not start, so nothing was answered. Run install.ps1 again, then start a new chat.");
                        }
                    }
                    if (type == "assistant" && LooksFabricated(e))
                    {
                        Kill(process);
                        SessionId = null; // do not continue a conversation that contains made-up results
                        throw new InvalidOperationException("The answer was discarded because it contained made-up tool results instead of real ones. Please ask again.");
                    }
                    if (type == "assistant") FenceBareSql(e);
                    if (type == "result") sawResult = true;
                    onEvent(e);
                }
                process.WaitForExit();
                ct.ThrowIfCancellationRequested();
                if (process.ExitCode != 0 && !sawResult)
                    throw new InvalidOperationException(Friendly((await stderr).Trim(), process.ExitCode));
            }
        }

        /// <summary>The command line for one turn. Built-in tools, user settings, hooks and plugins are all switched off:
        /// the database tools are the only thing Claude can use, and the user's other Claude Code setup cannot leak in.</summary>
        internal static string Arguments(string mcpConfig, string promptFile, string model, string sessionId)
        {
            var args = "-p --input-format stream-json --output-format stream-json --verbose --tools \"\" --setting-sources \"\" " +
                       $"--strict-mcp-config --mcp-config \"{mcpConfig}\" --allowedTools mcp__sql --system-prompt-file \"{promptFile}\"";
            if (!string.IsNullOrEmpty(model)) args += " --model " + model;
            if (sessionId != null) args += " --resume " + sessionId;
            return args;
        }

        /// <summary>
        /// Points Claude Code at Ollama and away from the user's Claude account: its own settings folder, no login, no telemetry.
        /// Every variable that could route a request elsewhere is removed first.
        /// </summary>
        internal static void UseLocalModel(System.Collections.Specialized.StringDictionary environment, string model)
        {
            foreach (var name in environment.Keys.Cast<string>().Where(k => k.StartsWith("anthropic_", StringComparison.OrdinalIgnoreCase) || k.StartsWith("claude", StringComparison.OrdinalIgnoreCase)).ToList())
                environment.Remove(name);
            environment["ANTHROPIC_BASE_URL"] = LocalAi.Url;
            environment["ANTHROPIC_AUTH_TOKEN"] = "local"; // Ollama ignores it, but Claude Code wants a value
            environment["ANTHROPIC_DEFAULT_HAIKU_MODEL"] = model; // background requests
            environment["CLAUDE_CODE_DISABLE_NONESSENTIAL_TRAFFIC"] = "1";
            // Ollama turns thinking on by default, which takes minutes on an ordinary PC and rarely changes the SQL.
            environment["CLAUDE_CODE_EXTRA_BODY"] = "{\"thinking\":{\"type\":\"disabled\"}}";
            environment["CLAUDE_CODE_MAX_OUTPUT_TOKENS"] = "4096"; // a small model stuck repeating itself stops here
            environment["CLAUDE_CONFIG_DIR"] = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SqlClaudeAgent", "local-ai");
        }

        /// <summary>One stream-json user message: the pasted screenshots first, then the text.</summary>
        internal static string UserMessage(string text, IReadOnlyList<byte[]> pngImages)
        {
            var content = new JArray();
            foreach (var png in pngImages ?? new byte[0][])
                content.Add(new JObject
                {
                    ["type"] = "image",
                    ["source"] = new JObject { ["type"] = "base64", ["media_type"] = "image/png", ["data"] = Convert.ToBase64String(png) },
                });
            content.Add(new JObject { ["type"] = "text", ["text"] = text });
            return new JObject
            {
                ["type"] = "user",
                ["message"] = new JObject { ["role"] = "user", ["content"] = content },
            }.ToString(Newtonsoft.Json.Formatting.None);
        }

        /// <summary>True when Claude's init event says the SQL tool server is up.</summary>
        internal static bool ToolsConnected(JObject init) =>
            (init["mcp_servers"] as JArray)?.Any(s => (string)s["name"] == "sql" && (string)s["status"] == "connected") == true;

        /// <summary>Some local models reply with SQL and no code block, which would lose the colours, the buttons and the "ran" label.</summary>
        internal static void FenceBareSql(JObject e)
        {
            foreach (var block in (e["message"]?["content"] as JArray ?? new JArray()).Where(b => (string)b["type"] == "text"))
            {
                var text = ((string)block["text"] ?? "").Trim();
                if (System.Text.RegularExpressions.Regex.IsMatch(text, @"^(SELECT\s[\s\S]*\sFROM\s|WITH\s+\S+\s+AS\s*\()[\s\S]*;$") && text.IndexOf("```", StringComparison.Ordinal) < 0)
                    block["text"] = "```sql\n" + text + "\n```";
            }
        }

        // A model without working tools sometimes types the tool call and its "result" as plain text.
        internal static bool LooksFabricated(JObject e) =>
            (e["message"]?["content"] as JArray)?.Any(b => (string)b["type"] == "text" &&
                ((string)b["text"] ?? "").IndexOf("<function_results>", StringComparison.Ordinal) >= 0) == true;

        Task<string> SchemaAsync(string connectionString, CancellationToken ct) => ServerOutputAsync("--schema", connectionString, ct);

        /// <summary>The tables, views, procedures and functions of the connected database, for the @ list.</summary>
        public async Task<List<DbObject>> ObjectsAsync(string connectionString, CancellationToken ct)
        {
            var objects = new List<DbObject>();
            foreach (var line in (await ServerOutputAsync("--objects", connectionString, ct)).Split('\n'))
            {
                var part = line.TrimEnd('\r').Split('\t');
                if (part.Length == 3) objects.Add(DbObject.FromLetter(part[0], part[1], part[2]));
            }
            return objects;
        }

        /// <summary>Columns of the referenced tables and views, and the definitions of referenced procedures and functions.</summary>
        public async Task<string> ReferencedAsync(string connectionString, IEnumerable<string> names, CancellationToken ct)
        {
            // shortcut: a name with a comma or a quote cannot travel in the argument list; it is described by name only
            var safe = names.Where(n => n.IndexOfAny(new[] { ',', '"' }) < 0).ToList();
            if (safe.Count == 0) return "";
            try { return (await ServerOutputAsync("--schema \"" + string.Join(",", safe) + "\"", connectionString, ct)).Trim() + "\n"; }
            catch (InvalidOperationException) { return ""; } // the question still goes through, and a real connection problem shows up there
        }

        async Task<string> ServerOutputAsync(string arguments, string connectionString, CancellationToken ct)
        {
            using (var process = Process.Start(Hidden(ServerPath, arguments, connectionString)))
            using (ct.Register(() => Kill(process)))
            {
                var stderr = process.StandardError.ReadToEndAsync();
                var output = await process.StandardOutput.ReadToEndAsync();
                process.WaitForExit();
                ct.ThrowIfCancellationRequested();
                if (process.ExitCode != 0)
                    throw new InvalidOperationException("Could not read the database. " + (await stderr).Trim());
                return output;
            }
        }

        static ProcessStartInfo Hidden(string file, string args, string connectionString)
        {
            var start = new ProcessStartInfo(file, args)
            {
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
            };
            start.EnvironmentVariables["SQLAGENT_CONNECTION"] = connectionString; // passed in memory only, never written to disk
            return start;
        }

        static void Kill(Process process)
        {
            try { process.Kill(); }
            catch (InvalidOperationException) { } // already exited
            catch (System.ComponentModel.Win32Exception) { } // exiting right now
        }

        static string Friendly(string stderr, int exitCode)
        {
            if (stderr.IndexOf("/login", StringComparison.OrdinalIgnoreCase) >= 0 || stderr.IndexOf("API key", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Claude Code is not signed in. Open a terminal, run `claude`, sign in, then ask again. To work without an account, choose \"Set up local AI\" in the model list.";
            return stderr.Length > 0 ? stderr : $"Claude Code stopped unexpectedly (exit code {exitCode}).";
        }

        string McpConfig() => new JObject
        {
            ["mcpServers"] = new JObject
            {
                ["sql"] = new JObject
                {
                    ["type"] = "stdio",
                    ["command"] = ServerPath,
                    ["args"] = new JArray(),
                    ["env"] = new JObject { ["SQLAGENT_CONNECTION"] = "${SQLAGENT_CONNECTION}" }, // Claude Code expands this from our environment
                },
            },
        }.ToString();

        static string FindClaude()
        {
            var installed = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".local", "bin", "claude.exe");
            if (File.Exists(installed)) return installed;
            var onPath = (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';')
                .Select(p => p.Trim().Trim('"'))
                .Where(p => p.Length > 0 && p.IndexOfAny(Path.GetInvalidPathChars()) < 0)
                .Select(p => Path.Combine(p, "claude.exe"))
                .FirstOrDefault(File.Exists);
            return onPath ?? throw new FileNotFoundException("Claude Code was not found. Install it from https://claude.com/claude-code, run `claude` once to sign in, then restart SSMS.");
        }
    }
}
