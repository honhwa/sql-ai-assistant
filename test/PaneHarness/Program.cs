// Drives the chat control outside SSMS. Arguments are actions, run in order:
//   --dark                      dark colours
//   --size 900x800              window size
//   --connect "label"           use the connection string in the SQLAGENT_CONNECTION environment variable
//   --image file.png            attach an image to the next --ask
//   --ask "question"            run a real turn through Claude Code and wait for it
//   --replay events.jsonl       show a recorded stream-json turn (first line: the question as plain text)
//   --open-steps                expand the newest turn's steps
//   --shot out.png              save a picture of the pane
//   --wait 2000                 wait (milliseconds), for example for the @ list to load
//   --type "@ord"               put text in the input box
//   --press Down                press a key in the input box (Down, Up, Enter, Tab, Escape)
//   --model "Local: qwen3:8b"   pick a model (this changes the saved setting); "Set up local AI…" opens the setup
//   --send                      send what is in the input box and wait for the answer
//   --stay                      keep the window open at the end
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Newtonsoft.Json.Linq;

namespace SqlAgent.Ssms
{
    static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            var app = new Application();
            PaneHost.OpenInQueryWindow = sql => { }; // shows the button, as inside SSMS
            var chat = new ChatControl();
            if (args.Contains("--dark"))
            {
                chat.Background = new SolidColorBrush(Color.FromRgb(0x1F, 0x1F, 0x1F));
                chat.Foreground = new SolidColorBrush(Color.FromRgb(0xE6, 0xE6, 0xE6));
            }
            var size = (Value(args, "--size") ?? "900x800").Split('x');
            var window = new Window { Title = "SQL AI Assistant (test harness)", Width = double.Parse(size[0]), Height = double.Parse(size[1]), Content = chat };
            var exit = 0;
            window.Loaded += async (s, e) =>
            {
                try { await RunAsync(chat, args); }
                catch (Exception ex) { Console.Error.WriteLine(ex); exit = 1; }
                if (!args.Contains("--stay")) window.Close();
            };
            app.Run(window);
            return exit;
        }

        static string Value(string[] args, string name)
        {
            var i = Array.IndexOf(args, name);
            return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
        }

        static async Task RunAsync(ChatControl chat, string[] args)
        {
            var images = new List<byte[]>();
            for (var i = 0; i < args.Length; i++)
            {
                var next = i + 1 < args.Length ? args[i + 1] : null;
                switch (args[i])
                {
                    case "--connect":
                        chat.UseConnection(Tuple.Create(Environment.GetEnvironmentVariable("SQLAGENT_CONNECTION"), next));
                        break;
                    case "--image":
                        images.Add(File.ReadAllBytes(next));
                        break;
                    case "--ask":
                        await chat.AskAsync(next, images.ToArray());
                        images.Clear();
                        break;
                    case "--replay":
                        var lines = File.ReadAllLines(next);
                        var turn = chat.BeginTurn(lines[0], null);
                        foreach (var line in lines.Skip(1).Where(l => l.StartsWith("{"))) chat.OnEvent(JObject.Parse(line));
                        chat.EndTurn(turn, null);
                        break;
                    case "--wait":
                        await Task.Delay(int.Parse(next));
                        break;
                    case "--type":
                        chat.SetInput(next);
                        break;
                    case "--press":
                        chat.PressKey((System.Windows.Input.Key)Enum.Parse(typeof(System.Windows.Input.Key), next));
                        break;
                    case "--model":
                        chat.ChooseModel(next);
                        break;
                    case "--send":
                        chat.Send();
                        await chat.LastSubmit;
                        break;
                    case "--open-steps":
                        chat.ExpandSteps();
                        break;
                    case "--shot":
                        await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                        await Task.Delay(300); // let scrolling and layout settle
                        const double scale = 1.5;
                        var picture = new RenderTargetBitmap((int)(chat.ActualWidth * scale), (int)(chat.ActualHeight * scale), 96 * scale, 96 * scale, PixelFormats.Pbgra32);
                        picture.Render(chat);
                        var encoder = new PngBitmapEncoder();
                        encoder.Frames.Add(BitmapFrame.Create(picture));
                        using (var file = File.Create(next)) encoder.Save(file);
                        break;
                }
            }
        }
    }
}
