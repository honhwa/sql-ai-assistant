using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SqlAgent.Ssms
{
    /// <summary>What the host (SSMS) plugs into the chat. All null outside SSMS, where the test harness runs the same control.</summary>
    static class PaneHost
    {
        public static object BackgroundKey, TextKey, ComboBoxStyleKey;        // SSMS theme resources
        public static Func<Tuple<string, string>> SelectedConnection;        // connection string + label of the Object Explorer selection
        public static Action<string> OpenInQueryWindow;                      // puts SQL into a new query window
    }

    /// <summary>
    /// The chat: connection header, transcript and input box, built in code.
    /// Each turn shows the question, a collapsed list of the steps Claude took, then the answer. A SQL answer carries
    /// a label that says whether that exact query was really run, and the rows it returned appear under it.
    /// </summary>
    public sealed class ChatControl : UserControl
    {
        sealed class Palette
        {
            public Brush Line, Soft, Accent, AccentSoft, Good, Warn, Bad, BadSoft, Keyword, Function, String, Comment, Number, Variable;
        }

        static Brush Hex(string argb) { var b = (Brush)new BrushConverter().ConvertFromString(argb); b.Freeze(); return b; }

        static readonly Palette LightPalette = new Palette
        {
            Line = Hex("#26000000"), Soft = Hex("#0A000000"), Accent = Hex("#0B66C3"), AccentSoft = Hex("#1A0B66C3"),
            Good = Hex("#1A7F37"), Warn = Hex("#9A6700"), Bad = Hex("#CF222E"), BadSoft = Hex("#14CF222E"),
            Keyword = Hex("#0000FF"), Function = Hex("#C000C0"), String = Hex("#A31515"), Comment = Hex("#008000"), Number = Hex("#098658"), Variable = Hex("#7A3E9D"),
        };

        static readonly Palette DarkPalette = new Palette
        {
            Line = Hex("#33FFFFFF"), Soft = Hex("#12FFFFFF"), Accent = Hex("#4FA3FF"), AccentSoft = Hex("#264FA3FF"),
            Good = Hex("#5FCF80"), Warn = Hex("#D9A441"), Bad = Hex("#FF7B72"), BadSoft = Hex("#1FFF7B72"),
            Keyword = Hex("#569CD6"), Function = Hex("#DCDCAA"), String = Hex("#CE9178"), Comment = Hex("#6A9955"), Number = Hex("#B5CEA8"), Variable = Hex("#9CDCFE"),
        };

        static readonly FontFamily Mono = new FontFamily("Cascadia Mono, Consolas, Courier New");
        const double CodeFontSize = 12.5;
        const int CollapsedCodeLines = 30;

        // A flat button: the stock WPF button ignores Background on hover and looks out of place in a dark theme.
        static readonly ControlTemplate FlatButton = (ControlTemplate)XamlReader.Parse(
            "<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>" +
            "<Border x:Name='b' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' CornerRadius='4' Padding='{TemplateBinding Padding}'>" +
            "<ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center' RecognizesAccessKey='False'/></Border>" +
            "<ControlTemplate.Triggers>" +
            "<Trigger Property='IsMouseOver' Value='True'><Setter TargetName='b' Property='Opacity' Value='0.75'/></Trigger>" +
            "<Trigger Property='IsEnabled' Value='False'><Setter TargetName='b' Property='Opacity' Value='0.4'/></Trigger>" +
            "</ControlTemplate.Triggers></ControlTemplate>");

        sealed class Step
        {
            public string Tool, Sql;
            public bool Ok;
            public JArray Columns, Rows;
            public bool Truncated;
            public StackPanel Host;
            public TextBlock Title;
        }

        sealed class Turn
        {
            public StackPanel Steps, Answer;
            public TextBlock StepsHeader;
            public readonly Dictionary<string, Step> Calls = new Dictionary<string, Step>();
            public readonly List<Step> Order = new List<Step>();
            public readonly StringBuilder AnswerText = new StringBuilder();
            public TextBlock Badge;     // on the answer's last SQL block
            public bool Failed;
        }

        readonly ClaudeRunner _claude = new ClaudeRunner();
        readonly StackPanel _log = new StackPanel { MaxWidth = 980, HorizontalAlignment = HorizontalAlignment.Stretch };
        readonly ScrollViewer _scroll;
        readonly TextBlock _connectionLabel = new TextBlock { VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, FontWeight = FontWeights.SemiBold };
        readonly System.Windows.Shapes.Ellipse _connectionDot = new System.Windows.Shapes.Ellipse { Width = 8, Height = 8, Margin = new Thickness(0, 1, 8, 0), VerticalAlignment = VerticalAlignment.Center, Fill = Brushes.Gray };
        readonly TextBlock _status = new TextBlock { Opacity = 0.7, VerticalAlignment = VerticalAlignment.Center };
        readonly System.Windows.Shapes.Ellipse _busyDot = new System.Windows.Shapes.Ellipse { Width = 7, Height = 7, Margin = new Thickness(0, 1, 7, 0), VerticalAlignment = VerticalAlignment.Center, Visibility = Visibility.Collapsed };
        readonly WrapPanel _attachments = new WrapPanel { Margin = new Thickness(0, 0, 0, 6) };
        readonly List<byte[]> _images = new List<byte[]>();
        readonly List<Action> _painters = new List<Action>();
        int _chromePainters; // painters of the header and footer, which outlive a conversation
        readonly ComboBox _model = new ComboBox { Width = 150, Margin = new Thickness(8, 0, 0, 0), VerticalAlignment = VerticalAlignment.Center, ToolTip = "The AI that answers in this chat" };
        const string LocalPrefix = "Local: ", SetUpLocal = "Set up local AI…";
        readonly Border _setup = new Border { Visibility = Visibility.Collapsed, BorderThickness = new Thickness(0, 0, 0, 1), Padding = new Thickness(14, 10, 14, 12) };
        CancellationTokenSource _setupCancel;
        string _chosenModel;
        readonly DispatcherTimer _clock = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        readonly TextBox _input;
        readonly Button _send;
        readonly StackPanel _mentionRows = new StackPanel();
        readonly TextBlock _mentionHint = new TextBlock { FontSize = 11.5, Opacity = 0.6, Margin = new Thickness(10, 7, 10, 3) };
        Border _mentionPanel;
        List<DbObject> _objects;          // tables, views, procedures and functions of the connected database; null until loaded
        string _objectsError;
        int _objectsLoad;
        List<DbObject> _shown = new List<DbObject>();
        int _mentionIndex, _mentionStart;
        string _connection, _database, _activity;
        DateTime _turnStarted;
        CancellationTokenSource _cancel;
        Turn _turn;

        static readonly string SettingsFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SqlClaudeAgent", "model.txt");

        Palette P
        {
            get
            {
                var c = (Background as SolidColorBrush)?.Color ?? Colors.White;
                return (c.R * 299 + c.G * 587 + c.B * 114) / 1000 < 128 ? DarkPalette : LightPalette;
            }
        }

        public ChatControl()
        {
            if (PaneHost.BackgroundKey != null) SetResourceReference(BackgroundProperty, PaneHost.BackgroundKey); else Background = Brushes.White;
            if (PaneHost.TextKey != null) SetResourceReference(ForegroundProperty, PaneHost.TextKey); else Foreground = Brushes.Black;
            FontSize = 13;

            // ---- header: which database, which model
            foreach (var name in new[] { "Default model", "Opus", "Sonnet", "Haiku", SetUpLocal }) _model.Items.Add(name);
            var saved = ReadSetting();
            if (saved.StartsWith(LocalPrefix)) _model.Items.Insert(_model.Items.Count - 1, saved);
            _model.SelectedIndex = saved == SetUpLocal ? 0 : Math.Max(0, _model.Items.IndexOf(saved));
            _chosenModel = (string)_model.SelectedItem;
            _model.SelectionChanged += (s, e) => OnModelChosen();
            if (PaneHost.ComboBoxStyleKey != null) _model.SetResourceReference(StyleProperty, PaneHost.ComboBoxStyleKey);
            AutomationProperties.SetName(_model, "Model");

            var header = new DockPanel { Margin = new Thickness(14, 9, 14, 9) };
            header.Children.Add(Docked(MakeButton("New chat", NewChat, toolTip: "Start a fresh conversation"), Dock.Right));
            header.Children.Add(Docked(MakeButton("Use selection", () => UseConnection(PaneHost.SelectedConnection?.Invoke()),
                toolTip: "Connect this chat to the server or database selected in Object Explorer"), Dock.Right));
            header.Children.Add(Docked(_model, Dock.Right));
            header.Children.Add(Docked(_connectionDot, Dock.Left));
            header.Children.Add(_connectionLabel);

            // ---- input: text, pasted screenshots, send
            _input = new TextBox
            {
                AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, MinHeight = 40, MaxHeight = 180,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto, BorderThickness = new Thickness(0), Background = Brushes.Transparent,
                Padding = new Thickness(2), VerticalContentAlignment = VerticalAlignment.Top,
            };
            FollowText(_input);
            _input.SetBinding(TextBoxBase.CaretBrushProperty, new Binding("Foreground") { Source = this });
            AutomationProperties.SetName(_input, "Message");
            _input.PreviewKeyDown += OnInputKey;
            _input.TextChanged += (s, e) => UpdateMentions();
            _input.SelectionChanged += (s, e) => UpdateMentions();
            _input.LostKeyboardFocus += (s, e) => HideMentions();
            DataObject.AddPastingHandler(_input, (s, e) => { if (PasteImage()) e.CancelCommand(); });
            _input.AllowDrop = true;
            _input.PreviewDragOver += (s, e) => { if (e.Data.GetDataPresent(DataFormats.FileDrop)) { e.Effects = DragDropEffects.Copy; e.Handled = true; } };
            _input.Drop += (s, e) => { foreach (var file in e.Data.GetData(DataFormats.FileDrop) as string[] ?? new string[0]) AttachFile(file); };

            _send = MakeButton("Send", () => { if (_cancel != null) _cancel.Cancel(); else Send(); }, primary: true);
            _send.MinWidth = 64;
            var attach = MakeButton("Add image", PickImage, toolTip: "Attach a screenshot. You can also paste one with Ctrl+V.");
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Bottom };
            buttons.Children.Add(attach);
            buttons.Children.Add(_send);

            var inputRow = new DockPanel();
            inputRow.Children.Add(Docked(buttons, Dock.Right));
            inputRow.Children.Add(_input);
            var inputStack = new StackPanel();
            inputStack.Children.Add(_attachments);
            inputStack.Children.Add(inputRow);
            var inputBox = new Border { CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1), Padding = new Thickness(10, 8, 8, 8), Child = inputStack };
            Paint(() => { inputBox.BorderBrush = P.Line; _busyDot.Fill = P.Accent; });

            var statusRow = new DockPanel { Margin = new Thickness(2, 6, 2, 0), MinHeight = 18 };
            statusRow.Children.Add(Docked(new TextBlock { Text = "Enter sends  ·  Shift+Enter new line  ·  @ references a table  ·  Ctrl+V screenshot", Opacity = 0.5, FontSize = 11.5, TextTrimming = TextTrimming.CharacterEllipsis }, Dock.Right));
            statusRow.Children.Add(Docked(_busyDot, Dock.Left));
            statusRow.Children.Add(_status);

            var footer = new StackPanel { Margin = new Thickness(14, 6, 14, 10), MaxWidth = 980 };
            var mentionStack = new StackPanel();
            mentionStack.Children.Add(_mentionHint);
            mentionStack.Children.Add(new ScrollViewer { Content = _mentionRows, MaxHeight = 240, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(0, 0, 0, 4) });
            _mentionPanel = new Border { CornerRadius = new CornerRadius(8), BorderThickness = new Thickness(1), Margin = new Thickness(0, 0, 0, 6), Child = mentionStack, Visibility = Visibility.Collapsed };
            Paint(() => { _mentionPanel.BorderBrush = P.Line; _mentionPanel.Background = P.Soft; });
            footer.Children.Add(_mentionPanel);
            footer.Children.Add(inputBox);
            footer.Children.Add(statusRow);

            _scroll = new ScrollViewer { Content = _log, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Padding = new Thickness(14, 4, 14, 4) };
            _scroll.PreviewMouseWheel += OnWheel;

            var headerLine = new Border { BorderThickness = new Thickness(0, 0, 0, 1), Child = header };
            Paint(() => { headerLine.BorderBrush = P.Line; _setup.BorderBrush = P.Line; _setup.Background = P.Soft; });
            var root = new DockPanel();
            root.Children.Add(Docked(headerLine, Dock.Top));
            root.Children.Add(Docked(_setup, Dock.Top));
            root.Children.Add(Docked(footer, Dock.Bottom));
            root.Children.Add(_scroll);
            Content = root;

            _connectionLabel.Text = "Not connected";
            _clock.Tick += (s, e) => ShowStatus();
            Unloaded += (s, e) => { _cancel?.Cancel(); _setupCancel?.Cancel(); }; // closing the tab stops the AI and any download
            _chromePainters = _painters.Count;
            ShowWelcome();
        }

        // ------------------------------------------------------------------ connection and conversation

        public void UseConnection(Tuple<string, string> connection)
        {
            if (connection == null) { AddNote("Select a server or database in Object Explorer first, then click \"Use selection\"."); return; }
            if (connection.Item1 == _connection) { LoadObjects(); return; } // clicking "Use selection" again refreshes the @ list
            var switched = _connection != null;
            _connection = connection.Item1;
            _objects = null;
            _objectsError = null;
            _database = connection.Item2;
            _connectionLabel.Text = connection.Item2;
            _connectionLabel.ToolTip = "Questions in this chat run against " + connection.Item2;
            _connectionDot.Fill = P.Good;
            LoadObjects();
            if (switched)
            {
                _claude.SessionId = null; // Claude's memory of the old database would mislead it
                AddNote("Switched to " + connection.Item2 + ". This is a new conversation.");
            }
        }

        // ------------------------------------------------------------------ local AI

        /// <summary>Picks an entry of the model list by name (used by the test harness).</summary>
        internal void ChooseModel(string name)
        {
            if (!_model.Items.Contains(name)) _model.Items.Insert(_model.Items.Count - 1, name);
            _model.SelectedItem = name;
        }

        void OnModelChosen()
        {
            var chosen = (string)_model.SelectedItem;
            if (chosen == null || chosen == _chosenModel) return;
            if (chosen == SetUpLocal)
            {
                _model.SelectedItem = _chosenModel; // the entry opens the setup; it is not a model
                ShowLocalSetup();
                return;
            }
            if (_cancel != null) // the running answer belongs to the old model
            {
                _model.SelectedItem = _chosenModel;
                AddNote("Wait for the answer, or stop it, before you change the model.");
                return;
            }
            // Never carry a local conversation over to Anthropic, or the other way round.
            if (_claude.SessionId != null && chosen.StartsWith(LocalPrefix) != _chosenModel.StartsWith(LocalPrefix))
            {
                _claude.SessionId = null;
                AddNote("Switched to " + chosen + ". This is a new conversation, so nothing said above is sent to it.");
            }
            _chosenModel = chosen;
            WriteSetting(chosen);
        }

        /// <summary>The setup card. It looks at this computer and offers only the next step: get Ollama, start it, download a model, or pick one.</summary>
        async void ShowLocalSetup()
        {
            _setupCancel?.Cancel();
            var cancel = _setupCancel = new CancellationTokenSource();
            var status = new TextBlock { Text = "Looking for Ollama…", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 8, 0, 8) };
            AutomationProperties.SetLiveSetting(status, AutomationLiveSetting.Polite);
            var actions = new WrapPanel();
            var title = new DockPanel();
            title.Children.Add(Docked(MakeButton("Close", () => { cancel.Cancel(); _setup.Visibility = Visibility.Collapsed; }, small: true), Dock.Right));
            title.Children.Add(new TextBlock { Text = "Local AI", FontSize = 15, FontWeight = FontWeights.SemiBold });
            var body = new StackPanel { MaxWidth = 980 };
            body.Children.Add(title);
            body.Children.Add(new TextBlock
            {
                Text = "Runs on this computer with the free app Ollama. No subscription, and your questions and data stay on this PC. Local models are slower and make more mistakes than Claude, so check their SQL.",
                TextWrapping = TextWrapping.Wrap, Opacity = 0.7, Margin = new Thickness(0, 4, 0, 0),
            });
            body.Children.Add(status);
            body.Children.Add(actions);
            _setup.Child = body;
            _setup.Visibility = Visibility.Visible;

            Button Action(string text, Action click, bool primary = false)
            {
                var button = MakeButton(text, click, primary);
                button.Margin = new Thickness(0, 0, 8, 4);
                actions.Children.Add(button);
                return button;
            }

            try
            {
                if (!await LocalAi.RunningAsync())
                {
                    if (cancel.IsCancellationRequested) return;
                    if (LocalAi.App == null)
                    {
                        status.Text = "Step 1 of 2: install Ollama, then come back and click \"Check again\".";
                        Action("Get Ollama", () => System.Diagnostics.Process.Start("https://ollama.com/download"), true);
                    }
                    else
                    {
                        status.Text = "Ollama is installed but not running.";
                        Action("Start Ollama", () => { System.Diagnostics.Process.Start(LocalAi.App); status.Text = "Starting Ollama. Give it a few seconds, then click \"Check again\"."; }, true);
                    }
                    Action("Check again", ShowLocalSetup);
                    return;
                }

                var models = await LocalAi.ModelsAsync(cancel.Token);
                if (cancel.IsCancellationRequested) return;
                status.Text = models.Count > 0 ? "Pick an installed model:" : "Step 2 of 2: download a model. " + LocalAi.Suggested + " is about 5 GB and is the one this app was tested with.";
                foreach (var model in models) Action(model, () => UseLocal(model), model == LocalAi.Suggested);

                var name = new TextBox { Text = models.Contains(LocalAi.Suggested) ? "" : LocalAi.Suggested, Width = 170, Padding = new Thickness(4, 3, 4, 3), Margin = new Thickness(0, 0, 8, 4), VerticalContentAlignment = VerticalAlignment.Center, Background = Brushes.Transparent, ToolTip = "A model name from ollama.com that supports tools" };
                FollowText(name);
                name.SetBinding(TextBoxBase.CaretBrushProperty, new Binding("Foreground") { Source = this });
                AutomationProperties.SetName(name, "Model to download");
                var download = new StackPanel { Orientation = Orientation.Horizontal }; // stays together when the row wraps
                if (models.Count > 0) download.Children.Add(new TextBlock { Text = "or download another:", Opacity = 0.7, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(4, 0, 8, 4) });
                download.Children.Add(name);
                var start = MakeButton("Download", () => Download(name.Text.Trim()), models.Count == 0);
                start.Margin = new Thickness(0, 0, 0, 4);
                download.Children.Add(start);
                actions.Children.Add(download);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex) { SetupFailed(ex); } // async void: anything that escapes would crash SSMS

            async void Download(string model)
            {
                if (model.Length == 0) { status.Text = "Type a model name from ollama.com first."; return; }
                if (LocalAi.IsCloud(model)) { status.Text = "That model runs in Ollama's cloud, not on this PC. Pick a local one."; return; }
                actions.Children.Clear();
                Action("Cancel download", ShowLocalSetup);
                try
                {
                    await LocalAi.PullAsync(model, text => { if (!cancel.IsCancellationRequested) status.Text = text; }, cancel.Token);
                    if (await LocalAi.CanAsync(model, "tools", cancel.Token)) { UseLocal(model); return; }
                    actions.Children.Clear();
                    status.Text = model + " cannot call tools, so it cannot use your database. Try " + LocalAi.Suggested + ".";
                    Action("Back", ShowLocalSetup);
                }
                catch (OperationCanceledException) { }
                catch (Exception ex) { SetupFailed(ex); }
            }

            void SetupFailed(Exception ex)
            {
                Log(ex);
                if (cancel.IsCancellationRequested) return;
                actions.Children.Clear();
                status.Text = ex.Message;
                Action("Check again", ShowLocalSetup);
            }

            void UseLocal(string model)
            {
                var item = LocalPrefix + model;
                ChooseModel(item);
                if (_chosenModel != item) return; // an answer is still running; the note explains
                _setup.Visibility = Visibility.Collapsed;
                _status.Text = "Using " + model + " on this PC. The first answer takes longer while it loads.";
            }
        }

        void NewChat()
        {
            _cancel?.Cancel();
            _claude.SessionId = null;
            _turn = null;
            _log.Children.Clear();
            _painters.RemoveRange(_chromePainters, _painters.Count - _chromePainters); // the old transcript no longer needs repainting
            _images.Clear();
            _attachments.Children.Clear();
            _status.Text = "";
            ShowWelcome();
        }

        void ShowWelcome()
        {
            var panel = new StackPanel { Margin = new Thickness(0, 28, 0, 0), Tag = "welcome" };
            panel.Children.Add(new TextBlock { Text = "SQL AI Assistant", FontSize = 20, FontWeight = FontWeights.SemiBold });
            panel.Children.Add(new TextBlock
            {
                Text = "Ask for a query, a fix, or a fact about the selected database. Answers are checked against the real schema, and queries are run before you see them.",
                TextWrapping = TextWrapping.Wrap, Opacity = 0.7, Margin = new Thickness(0, 6, 0, 14), MaxWidth = 560, HorizontalAlignment = HorizontalAlignment.Left,
            });
            foreach (var example in new[] { "Describe this database: the main tables and how they relate.", "Which tables have the most rows?", "Fix this query: " })
            {
                var link = new TextBlock { Text = example.TrimEnd(' ', ':') + (example.EndsWith(": ") ? " (then paste it)" : ""), Margin = new Thickness(0, 3, 0, 3), Cursor = Cursors.Hand, HorizontalAlignment = HorizontalAlignment.Left };
                Paint(() => link.Foreground = P.Accent);
                link.MouseLeftButtonUp += (s, e) => { _input.Text = example; _input.CaretIndex = example.Length; _input.Focus(); };
                panel.Children.Add(link);
            }
            panel.Children.Add(new TextBlock { Text = "Type @ to reference a table, view, procedure or function. You can also paste a screenshot of a question.", Opacity = 0.6, Margin = new Thickness(0, 8, 0, 0) });
            _log.Children.Add(panel);
        }

        internal void Send()
        {
            var prompt = _input.Text.Trim();
            if (prompt.Length == 0 && _images.Count == 0) return;
            if (_connection == null)
            {
                UseConnection(PaneHost.SelectedConnection?.Invoke()); // pick up the Object Explorer selection without an extra click
                if (_connection == null) return;
            }
            if (prompt.Length == 0) prompt = "Answer the question in the screenshot.";

            var images = _images.ToArray();
            _input.Clear();
            _images.Clear();
            _attachments.Children.Clear();
            var local = _chosenModel.StartsWith(LocalPrefix);
            _claude.LocalModel = local ? _chosenModel.Substring(LocalPrefix.Length) : null;
            _claude.Model = local || _model.SelectedIndex <= 0 ? null : _chosenModel.ToLowerInvariant();
            LastSubmit = AskAsync(prompt, images, Mentions.ReferencedIn(prompt, _objects)); // reports its own errors in the transcript
        }

        /// <summary>Runs one question to the end. Never throws: failures become an error card.</summary>
        /// <summary>The turn started by the last Send (the test harness waits for it).</summary>
        internal System.Threading.Tasks.Task LastSubmit { get; private set; }

        internal async System.Threading.Tasks.Task AskAsync(string prompt, IReadOnlyList<byte[]> images, IReadOnlyList<DbObject> referenced = null)
        {
            var turn = (Turn)BeginTurn(prompt, images);
            _cancel = new CancellationTokenSource();
            _send.Content = "Stop";
            try
            {
                var sent = prompt;
                if (referenced != null && referenced.Count > 0)
                {
                    _activity = "Reading " + string.Join(", ", referenced.Take(3).Select(o => o.Name)) + (referenced.Count > 3 ? "…" : "");
                    ShowStatus();
                    var details = await _claude.ReferencedAsync(_connection, referenced.Select(o => o.Quoted), _cancel.Token);
                    if (details.Length > 0) sent += "\n\n<referenced_objects>\n" + details + "</referenced_objects>";
                    _activity = "Thinking";
                }
                await _claude.RunAsync(sent, images, _connection, OnEvent, _cancel.Token); // events arrive on the UI thread
                EndTurn(turn, null);
            }
            catch (OperationCanceledException) { EndTurn(turn, "Stopped."); }
            catch (Exception ex)
            {
                turn.Failed = true;
                Log(ex);
                AddError(ex.Message);
                EndTurn(turn, "");
            }
            finally
            {
                _cancel.Dispose();
                _cancel = null;
                _send.Content = "Send";
            }
        }

        // ------------------------------------------------------------------ one turn

        internal object BeginTurn(string prompt, IReadOnlyList<byte[]> images)
        {
            var welcome = _log.Children.OfType<FrameworkElement>().FirstOrDefault(c => (c.Tag as string) == "welcome");
            if (welcome != null) _log.Children.Remove(welcome);

            var question = new StackPanel();
            question.Children.Add(new TextBlock { Text = "You", FontSize = 11, Opacity = 0.6, Margin = new Thickness(0, 0, 0, 2) });
            foreach (var png in images ?? new byte[0][])
                question.Children.Add(new Image { Source = Decode(png), MaxHeight = 140, MaxWidth = 420, Stretch = Stretch.Uniform, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 2, 0, 4) });
            question.Children.Add(PlainText(prompt));
            var bubble = new Border { CornerRadius = new CornerRadius(8), Padding = new Thickness(12, 8, 12, 8), Margin = new Thickness(0, 16, 0, 8), Child = question };
            Paint(() => bubble.Background = P.AccentSoft);
            _log.Children.Add(bubble);

            var turn = new Turn
            {
                StepsHeader = new TextBlock { Opacity = 0.7, Cursor = Cursors.Hand, Margin = new Thickness(0, 2, 0, 2), Visibility = Visibility.Collapsed, Focusable = true },
                Steps = new StackPanel { Visibility = Visibility.Collapsed, Margin = new Thickness(12, 2, 0, 6) },
                Answer = new StackPanel { Margin = new Thickness(0, 4, 0, 0) },
            };
            turn.StepsHeader.MouseLeftButtonUp += (s, e) => ToggleSteps(turn);
            turn.StepsHeader.KeyDown += (s, e) => { if (e.Key == Key.Enter || e.Key == Key.Space) ToggleSteps(turn); };
            _log.Children.Add(turn.StepsHeader);
            _log.Children.Add(turn.Steps);
            _log.Children.Add(turn.Answer);
            _turn = turn;

            _turnStarted = DateTime.Now;
            _activity = "Thinking";
            _busyDot.Visibility = Visibility.Visible;
            _busyDot.BeginAnimation(OpacityProperty, new DoubleAnimation(1, 0.25, TimeSpan.FromSeconds(0.8)) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever });
            _clock.Start();
            ShowStatus();
            _scroll.ScrollToEnd();
            return turn;
        }

        internal void OnEvent(JObject e)
        {
            var turn = _turn;
            if (turn == null) return;
            var blocks = (e["message"]?["content"] as JArray)?.OfType<JObject>() ?? Enumerable.Empty<JObject>();
            switch ((string)e["type"])
            {
                case "assistant":
                    foreach (var block in blocks)
                    {
                        if ((string)block["type"] == "text" && ((string)block["text"] ?? "").Trim().Length > 0)
                        {
                            turn.AnswerText.AppendLine((string)block["text"]);
                            Follow(() => RenderMarkdown((string)block["text"], turn.Answer, turn));
                            _activity = "Writing";
                        }
                        else if ((string)block["type"] == "tool_use")
                        {
                            DemoteAnswer(turn); // text before a tool call was a working note, not the answer
                            Follow(() => AddStep(turn, (string)block["id"], (string)block["name"], block["input"] as JObject));
                        }
                    }
                    break;
                case "user":
                    foreach (var block in blocks.Where(b => (string)b["type"] == "tool_result"))
                    {
                        Follow(() => CompleteStep(turn, (string)block["tool_use_id"], ResultText(block["content"]), (bool?)block["is_error"] == true));
                        _activity = "Thinking";
                    }
                    break;
                case "result":
                    if ((bool?)e["is_error"] == true) { turn.Failed = true; AddError(FriendlyError((string)e["result"])); }
                    break;
            }
            ShowStatus();
        }

        internal void EndTurn(object state, string status)
        {
            var turn = (Turn)state;
            _clock.Stop();
            _busyDot.BeginAnimation(OpacityProperty, null);
            _busyDot.Visibility = Visibility.Collapsed;
            _activity = null;
            UpdateStepsHeader(turn);
            if (status == null) Follow(() => LabelAnswer(turn));
            if (turn.Answer.Children.Count == 0 && turn.Order.Count > 0 && status == null) ToggleSteps(turn, true); // nothing to read but the steps
            _status.Text = status ?? $"Done in {(DateTime.Now - _turnStarted).TotalSeconds:0} s";
        }

        void ShowStatus()
        {
            if (_activity != null) _status.Text = $"{_activity}…  {(DateTime.Now - _turnStarted).TotalSeconds:0} s";
            if (_turn != null) UpdateStepsHeader(_turn);
        }

        // ------------------------------------------------------------------ steps (tool calls)

        void AddStep(Turn turn, string id, string name, JObject input)
        {
            var tool = name.StartsWith("mcp__sql__") ? name.Substring("mcp__sql__".Length) : name;
            var step = new Step { Tool = tool, Sql = (string)input?["sql"], Host = new StackPanel { Margin = new Thickness(0, 4, 0, 8) } };
            string title;
            switch (tool)
            {
                case "get_schema": title = "Read the schema" + ((string)input?["tables"] != null ? ": " + (string)input["tables"] : ""); _activity = "Reading the schema"; break;
                case "run_select_query": title = "Ran a query"; _activity = "Running a query"; break;
                case "check_query": title = "Checked a query without running it"; _activity = "Checking the query"; break;
                case "test_query": title = "Tested the query on sample data"; _activity = "Testing on sample data"; break;
                case "explain_query": title = "Read the execution plan"; _activity = "Reading the execution plan"; break;
                case "run_write_query": title = "Asked to change the database"; _activity = "Waiting for your approval"; break;
                default: title = tool; _activity = "Working"; break;
            }
            step.Title = new TextBlock { Text = title, FontWeight = FontWeights.SemiBold, FontSize = 12, Margin = new Thickness(0, 0, 0, 3) };
            step.Host.Children.Add(step.Title);
            var setup = (string)input?["setup_sql"];
            if (setup != null) step.Host.Children.Add(CodeBlock(setup, "sql", "Sample data", out _));
            if (step.Sql != null) step.Host.Children.Add(CodeBlock(step.Sql, "sql", null, out _));
            turn.Steps.Children.Add(step.Host);
            turn.Order.Add(step);
            if (id != null) turn.Calls[id] = step;
            UpdateStepsHeader(turn);
        }

        void CompleteStep(Turn turn, string id, string text, bool isError)
        {
            Step step;
            if (id == null || !turn.Calls.TryGetValue(id, out step)) return;
            if (isError)
            {
                step.Title.Text += "  ·  failed";
                step.Host.Children.Add(Colored(PlainText(text), p => p.Bad));
                return;
            }
            if (step.Tool == "run_write_query" && text.StartsWith("DENIED"))
            {
                step.Title.Text = "Change denied. Nothing was run.";
                return;
            }
            step.Ok = true;
            JObject json = null;
            if (text.StartsWith("{"))
                try
                {
                    // decimals keep their scale this way: 460.00 must not be shown as 460
                    using (var reader = new JsonTextReader(new StringReader(text)) { FloatParseHandling = FloatParseHandling.Decimal })
                        json = JObject.Load(reader);
                }
                catch (JsonReaderException) { }
            foreach (var warning in json?["warnings"] as JArray ?? new JArray())
                step.Host.Children.Add(Colored(PlainText("Warning: " + (string)warning), p => p.Warn));
            if (json?["columns"] is JArray columns && json["rows"] is JArray rows)
            {
                step.Columns = columns;
                step.Rows = rows;
                step.Truncated = (bool?)json["truncated"] == true;
                step.Title.Text += $"  ·  {RowCount(step)}";
                if (step.Tool != "check_query") step.Host.Children.Add(ResultGrid(columns, rows));
            }
            else if (step.Tool == "run_write_query") step.Title.Text = "Change applied  ·  rows affected: " + string.Join(", ", (json?["rows_affected"] as JArray ?? new JArray()).Select(r => r.ToString()));
            else if (step.Tool != "check_query") step.Host.Children.Add(CodeBlock(text.Length > 4000 ? text.Substring(0, 4000) + "\n..." : text, "text", "Output", out _));
        }

        static string RowCount(Step step) => (step.Truncated ? "first " : "") + step.Rows.Count + (step.Rows.Count == 1 ? " row" : " rows");

        void UpdateStepsHeader(Turn turn)
        {
            if (turn.Order.Count == 0) return;
            turn.StepsHeader.Visibility = Visibility.Visible;
            var open = turn.Steps.Visibility == Visibility.Visible;
            var running = turn == _turn && _activity != null;
            turn.StepsHeader.Text = (open ? "▾  " : "▸  ") + turn.Order.Count + (turn.Order.Count == 1 ? " step" : " steps")
                + (running ? "  ·  " + _activity + "…" : "  ·  " + turn.Order[turn.Order.Count - 1].Title.Text);
        }

        /// <summary>Opens the newest turn's steps (used by the test harness to photograph them).</summary>
        internal void ExpandSteps()
        {
            if (_turn == null) return;
            ToggleSteps(_turn, true);
            _turn.StepsHeader.BringIntoView();
        }

        void ToggleSteps(Turn turn, bool? open = null)
        {
            turn.Steps.Visibility = open ?? turn.Steps.Visibility != Visibility.Visible ? Visibility.Visible : Visibility.Collapsed;
            UpdateStepsHeader(turn);
        }

        void DemoteAnswer(Turn turn)
        {
            if (turn.Answer.Children.Count == 0) return;
            var note = turn.AnswerText.ToString().Trim();
            turn.Answer.Children.Clear();
            turn.AnswerText.Clear();
            turn.Badge = null;
            var text = PlainText(note);
            text.Opacity = 0.75;
            turn.Steps.Children.Add(text);
        }

        // ------------------------------------------------------------------ the answer

        // Says, from what really happened in this turn, whether the answer's SQL was run. Claude's own claims are not used.
        void LabelAnswer(Turn turn)
        {
            var sql = Markdown.LastSql(turn.AnswerText.ToString());
            if (sql == null || turn.Badge == null) return;
            var normal = SqlText.Normalize(sql);
            Step ran = null, wrote = null, tested = null, checkedOnly = null;
            foreach (var step in turn.Order.Where(s => s.Ok && s.Sql != null))
            {
                if (step.Tool == "test_query") { if (SqlText.Normalize(step.Sql, true) == SqlText.Normalize(sql, true)) tested = step; }
                else if (SqlText.Normalize(step.Sql) != normal) continue;
                else if (step.Tool == "run_select_query") ran = step;
                else if (step.Tool == "run_write_query") wrote = step;
                else if (step.Tool == "check_query") checkedOnly = step;
            }

            var shown = ran ?? tested;
            if (ran != null) SetBadge(turn.Badge, "✓ Ran on " + (_database ?? "the database") + "  ·  " + RowCount(ran), p => p.Good, "This exact query was executed against the connected database before it was shown.");
            else if (wrote != null) SetBadge(turn.Badge, "✓ Ran after your approval", p => p.Good, "You approved this statement and it was executed.");
            else if (tested != null) SetBadge(turn.Badge, "✓ Tested on sample data  ·  " + RowCount(tested), p => p.Good, "The tables are not in this database, so the query was run against sample rows built from the question.");
            else if (checkedOnly != null) SetBadge(turn.Badge, "✓ Compiles against " + (_database ?? "the database") + "  ·  not run", p => p.Good, "Table names, column names and types were checked against the real database. The statement was not executed.");
            else SetBadge(turn.Badge, "Not run", p => p.Warn, "This query was not executed or checked. Review it before you rely on it.");

            if (shown != null && shown.Rows != null)
            {
                turn.Answer.Children.Add(new TextBlock { Text = "Result  ·  " + RowCount(shown), FontSize = 11.5, Opacity = 0.65, Margin = new Thickness(0, 8, 0, 2) });
                turn.Answer.Children.Add(ResultGrid(shown.Columns, shown.Rows));
            }
        }

        void SetBadge(TextBlock badge, string text, Func<Palette, Brush> color, string toolTip)
        {
            badge.Text = text;
            badge.ToolTip = toolTip;
            Paint(() => badge.Foreground = color(P));
        }

        // Text runs become selectable rich text; code and tables become their own boxes.
        void RenderMarkdown(string markdown, Panel into, Turn turn)
        {
            FlowDocument document = null;
            Paragraph lastListItem = null;
            Action flush = () =>
            {
                if (lastListItem != null) lastListItem.Margin = new Thickness(lastListItem.Margin.Left, 0, 0, 8);
                lastListItem = null;
                if (document == null) return;
                var box = new RichTextBox
                {
                    Document = document, IsReadOnly = true, IsDocumentEnabled = true, BorderThickness = new Thickness(0),
                    Background = Brushes.Transparent, Padding = new Thickness(0),
                    Margin = new Thickness(-5, 2, 0, 2), // RichTextBox insets its text by 5 px
                };
                FollowText(box);
                into.Children.Add(box);
                document = null;
            };

            foreach (var block in Markdown.Parse(markdown))
            {
                if (block.Kind == MdKind.Code)
                {
                    flush();
                    TextBlock badge;
                    into.Children.Add(CodeBlock(block.Code, block.Language, null, out badge));
                    if (turn != null && IsSql(block.Language, block.Code)) turn.Badge = badge;
                    continue;
                }
                if (block.Kind == MdKind.Table)
                {
                    flush();
                    var header = new JArray(block.Rows[0].Select(cell => string.Concat(cell.Select(s => s.Text))));
                    var rows = new JArray(block.Rows.Skip(1).Select(r => new JArray(Enumerable.Range(0, header.Count).Select(i => i < r.Count ? string.Concat(r[i].Select(s => s.Text)) : ""))));
                    into.Children.Add(ResultGrid(header, rows));
                    continue;
                }

                if (document == null) document = new FlowDocument { PagePadding = new Thickness(0), FontFamily = FontFamily, FontSize = FontSize, TextAlignment = TextAlignment.Left };
                var paragraph = new Paragraph { Margin = new Thickness(0, 0, 0, 8), LineHeight = FontSize * 1.5 };
                if (block.Kind != MdKind.ListItem && lastListItem != null)
                {
                    lastListItem.Margin = new Thickness(lastListItem.Margin.Left, 0, 0, 8);
                    lastListItem = null;
                }
                switch (block.Kind)
                {
                    case MdKind.Heading:
                        paragraph.FontSize = block.Level <= 1 ? 17 : block.Level == 2 ? 15 : 13.5;
                        paragraph.FontWeight = FontWeights.SemiBold;
                        paragraph.LineHeight = double.NaN;
                        paragraph.Margin = new Thickness(0, 8, 0, 6);
                        break;
                    case MdKind.ListItem:
                        paragraph.Margin = new Thickness(18 + 18 * block.Level, 0, 0, 3);
                        paragraph.TextIndent = -16;
                        paragraph.Inlines.Add(new Run(block.Marker + (block.Marker == "•" ? "   " : "  ")));
                        lastListItem = paragraph;
                        break;
                    case MdKind.Quote:
                        paragraph.BorderThickness = new Thickness(3, 0, 0, 0);
                        paragraph.Padding = new Thickness(10, 0, 0, 0);
                        Paint(() => paragraph.BorderBrush = P.Line);
                        break;
                    case MdKind.Rule:
                        paragraph.BorderThickness = new Thickness(0, 0, 0, 1);
                        paragraph.FontSize = 2;
                        paragraph.LineHeight = double.NaN;
                        Paint(() => paragraph.BorderBrush = P.Line);
                        break;
                }
                foreach (var span in block.Spans) paragraph.Inlines.Add(InlineFor(span));
                document.Blocks.Add(paragraph);
            }
            flush();
        }

        Inline InlineFor(MdSpan span)
        {
            var run = new Run(span.Text);
            if (span.Bold) run.FontWeight = FontWeights.SemiBold;
            if (span.Italic) run.FontStyle = FontStyles.Italic;
            if (span.Code)
            {
                run.FontFamily = Mono;
                run.FontSize = CodeFontSize;
                Paint(() => run.Background = P.Soft);
            }
            if (span.Link == null) return run;
            var link = new Hyperlink(run) { NavigateUri = new Uri(span.Link), ToolTip = span.Link };
            Paint(() => link.Foreground = P.Accent);
            link.RequestNavigate += (s, e) => { try { System.Diagnostics.Process.Start(e.Uri.AbsoluteUri); } catch (Exception) { } e.Handled = true; };
            return link;
        }

        static bool IsSql(string language, string code) =>
            language == "sql" || language == "tsql" || language == "t-sql" ||
            language == "" && Regex.IsMatch(code, @"^\s*(--.*\n\s*)*(SELECT|WITH|INSERT|UPDATE|DELETE|MERGE|CREATE|ALTER|DROP|DECLARE|EXEC)\b", RegexOptions.IgnoreCase);

        /// <summary>A code box: a slim header (what it is, status label, Copy, Open in query window) over coloured, selectable code.</summary>
        FrameworkElement CodeBlock(string code, string language, string label, out TextBlock badge)
        {
            var sql = IsSql(language ?? "", code);
            var document = new FlowDocument { PagePadding = new Thickness(0), FontFamily = Mono, FontSize = CodeFontSize, TextAlignment = TextAlignment.Left };
            var paragraph = new Paragraph { Margin = new Thickness(0), LineHeight = CodeFontSize * 1.45 };
            document.Blocks.Add(paragraph);
            if (sql) Paint(() => Highlight(paragraph, code));
            else paragraph.Inlines.Add(new Run(code));

            // Code never wraps: the page is as wide as the longest line and the box scrolls sideways.
            var lines = code.Split('\n');
            var longest = lines.OrderByDescending(l => l.Length).First().Replace("\t", "    ");
            document.PageWidth = new FormattedText(longest + "  ", CultureInfo.CurrentCulture, FlowDirection.LeftToRight, new Typeface(Mono, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
                CodeFontSize, Brushes.Black, VisualTreeHelper.GetDpi(this).PixelsPerDip).WidthIncludingTrailingWhitespace + 12;

            var body = new RichTextBox
            {
                Document = document, IsReadOnly = true, BorderThickness = new Thickness(0), Background = Brushes.Transparent,
                Padding = new Thickness(7, 8, 8, 8), HorizontalScrollBarVisibility = ScrollBarVisibility.Auto, VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
            };
            FollowText(body);

            badge = new TextBlock { FontSize = 11.5, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(10, 0, 0, 0) };
            var header = new DockPanel { Margin = new Thickness(10, 3, 4, 3), LastChildFill = false };
            header.Children.Add(Docked(new TextBlock { Text = label ?? (sql ? "SQL" : string.IsNullOrEmpty(language) ? "Text" : language.ToUpperInvariant()), FontSize = 11, Opacity = 0.6, VerticalAlignment = VerticalAlignment.Center }, Dock.Left));
            header.Children.Add(Docked(badge, Dock.Left));
            if (sql && PaneHost.OpenInQueryWindow != null)
                header.Children.Add(Docked(MakeButton("Open in query window", () => PaneHost.OpenInQueryWindow(code), small: true, toolTip: "Put this SQL in a new SSMS query window"), Dock.Right));
            Button copy = null;
            copy = MakeButton("Copy", () =>
            {
                try { Clipboard.SetDataObject(code, true); copy.Content = "Copied"; }
                catch (System.Runtime.InteropServices.ExternalException) { copy.Content = "Clipboard busy"; } // another program holds the clipboard
                var reset = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1.5) };
                reset.Tick += (s, e) => { reset.Stop(); copy.Content = "Copy"; };
                reset.Start();
            }, small: true, toolTip: "Copy to the clipboard");
            header.Children.Add(Docked(copy, Dock.Right));

            var stack = new StackPanel();
            var headerLine = new Border { BorderThickness = new Thickness(0, 0, 0, 1), Child = header };
            stack.Children.Add(headerLine);
            stack.Children.Add(body);
            if (lines.Length > CollapsedCodeLines + 5)
            {
                var lineHeight = CodeFontSize * 1.45;
                body.MaxHeight = CollapsedCodeLines * lineHeight + 16;
                var more = new TextBlock { Text = $"Show all {lines.Length} lines", Cursor = Cursors.Hand, FontSize = 11.5, Margin = new Thickness(10, 4, 10, 6) };
                Paint(() => more.Foreground = P.Accent);
                more.MouseLeftButtonUp += (s, e) =>
                {
                    var collapsed = double.IsInfinity(body.MaxHeight);
                    body.MaxHeight = collapsed ? CollapsedCodeLines * lineHeight + 16 : double.PositiveInfinity;
                    more.Text = collapsed ? $"Show all {lines.Length} lines" : "Show less";
                };
                stack.Children.Add(more);
            }
            var box = new Border { CornerRadius = new CornerRadius(6), BorderThickness = new Thickness(1), Margin = new Thickness(0, 4, 0, 6), Child = stack, SnapsToDevicePixels = true };
            Paint(() => { box.BorderBrush = P.Line; box.Background = P.Soft; headerLine.BorderBrush = P.Line; });
            return box;
        }

        void Highlight(Paragraph paragraph, string code)
        {
            paragraph.Inlines.Clear();
            var p = P;
            var position = 0;
            foreach (var token in SqlText.Tokens(code))
            {
                Brush brush;
                switch (token.Kind)
                {
                    case SqlTokenKind.Keyword: brush = p.Keyword; break;
                    case SqlTokenKind.Function: brush = p.Function; break;
                    case SqlTokenKind.String: brush = p.String; break;
                    case SqlTokenKind.Comment: brush = p.Comment; break;
                    case SqlTokenKind.Number: brush = p.Number; break;
                    case SqlTokenKind.Variable: brush = p.Variable; break;
                    default: continue; // plain text is added with the gap before the next coloured token
                }
                if (token.Start > position) paragraph.Inlines.Add(new Run(code.Substring(position, token.Start - position)));
                paragraph.Inlines.Add(new Run(code.Substring(token.Start, token.Length)) { Foreground = brush });
                position = token.Start + token.Length;
            }
            if (position < code.Length) paragraph.Inlines.Add(new Run(code.Substring(position)));
        }

        /// <summary>Rows as a grid. Used for real query results and for Markdown tables, so both look the same.</summary>
        FrameworkElement ResultGrid(JArray columns, JArray rows)
        {
            var table = new DataTable();
            for (var i = 0; i < columns.Count; i++) table.Columns.Add("c" + i); // positional names: real ones can repeat or break binding paths
            foreach (var row in rows.OfType<JArray>())
                table.Rows.Add(row.Select(v => v.Type == JTokenType.Null ? "NULL" : v.Type == JTokenType.Boolean ? ((bool)v ? "1" : "0") : Convert.ToString(((JValue)v).Value, CultureInfo.InvariantCulture)).ToArray<object>());

            var grid = new DataGrid
            {
                ItemsSource = table.DefaultView, AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false, CanUserSortColumns = false,
                CanUserReorderColumns = false, HeadersVisibility = DataGridHeadersVisibility.Column, GridLinesVisibility = DataGridGridLinesVisibility.Horizontal,
                Background = Brushes.Transparent, RowBackground = Brushes.Transparent, BorderThickness = new Thickness(1), MaxHeight = 330,
                Margin = new Thickness(0, 4, 0, 6), HorizontalAlignment = HorizontalAlignment.Left, ClipboardCopyMode = DataGridClipboardCopyMode.IncludeHeader,
                SelectionUnit = DataGridSelectionUnit.CellOrRowHeader, RowHeight = 24, ColumnHeaderHeight = 26,
            };
            FollowText(grid);
            var headerStyle = new Style(typeof(DataGridColumnHeader));
            headerStyle.Setters.Add(new Setter(FontWeightProperty, FontWeights.SemiBold));
            headerStyle.Setters.Add(new Setter(PaddingProperty, new Thickness(9, 0, 9, 0)));
            headerStyle.Setters.Add(new Setter(BorderThicknessProperty, new Thickness(0, 0, 0, 1)));
            headerStyle.Setters.Add(new Setter(ForegroundProperty, new Binding("Foreground") { Source = this }));
            Paint(() =>
            {
                var style = new Style(typeof(DataGridColumnHeader), headerStyle);
                style.Setters.Add(new Setter(BackgroundProperty, P.Soft));
                style.Setters.Add(new Setter(BorderBrushProperty, P.Line));
                grid.ColumnHeaderStyle = style;
                grid.BorderBrush = P.Line;
                grid.HorizontalGridLinesBrush = P.Line;
            });

            for (var i = 0; i < columns.Count; i++)
            {
                var index = i;
                var name = (string)columns[i];
                var numeric = rows.Count > 0 && rows.OfType<JArray>().All(r => index < r.Count && (r[index].Type == JTokenType.Null || r[index].Type == JTokenType.Integer || r[index].Type == JTokenType.Float));
                var cell = new Style(typeof(TextBlock));
                cell.Setters.Add(new Setter(MarginProperty, new Thickness(9, 0, 9, 0)));
                cell.Setters.Add(new Setter(VerticalAlignmentProperty, VerticalAlignment.Center));
                if (numeric) cell.Setters.Add(new Setter(TextBlock.TextAlignmentProperty, TextAlignment.Right));
                grid.Columns.Add(new DataGridTextColumn
                {
                    // a TextBlock header keeps underscores, which a string header would treat as an access key
                    Header = new TextBlock { Text = string.IsNullOrEmpty(name) ? "(no name)" : name },
                    Binding = new Binding("[c" + i + "]"),
                    ElementStyle = cell,
                    MaxWidth = 420,
                });
            }
            return grid;
        }

        // ------------------------------------------------------------------ messages

        void AddError(string text)
        {
            var stack = new StackPanel();
            var title = new TextBlock { Text = "That did not work", FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 2) };
            stack.Children.Add(title);
            stack.Children.Add(PlainText(string.IsNullOrWhiteSpace(text) ? "Claude Code stopped without an answer." : text.Trim()));
            var card = new Border { BorderThickness = new Thickness(3, 0, 0, 0), Padding = new Thickness(10, 8, 10, 8), Margin = new Thickness(0, 8, 0, 8), CornerRadius = new CornerRadius(2), Child = stack };
            Paint(() => { card.BorderBrush = P.Bad; card.Background = P.BadSoft; title.Foreground = P.Bad; });
            Follow(() => _log.Children.Add(card));
        }

        static string FriendlyError(string text)
        {
            text = text ?? "";
            if (text.IndexOf("/login", StringComparison.OrdinalIgnoreCase) >= 0 || text.IndexOf("API key", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Claude Code is not signed in. Open a terminal, run `claude`, sign in, then ask again.";
            return text;
        }

        void AddNote(string text)
        {
            var note = PlainText(text);
            note.Opacity = 0.7;
            note.FontStyle = FontStyles.Italic;
            Follow(() => _log.Children.Add(note));
        }

        static string ResultText(JToken content) =>
            content is JArray parts ? string.Join("\n", parts.Select(p => (string)p["text"]).Where(t => t != null)) : (string)content ?? "";

        // ------------------------------------------------------------------ screenshots

        // ------------------------------------------------------------------ @ references

        async void LoadObjects()
        {
            var load = ++_objectsLoad;
            try
            {
                var objects = await _claude.ObjectsAsync(_connection, CancellationToken.None);
                if (load != _objectsLoad) return; // a newer selection took over
                _objects = objects;
                _objectsError = null;
            }
            catch (Exception ex) // async void: anything that escapes would crash SSMS
            {
                if (load != _objectsLoad) return;
                _objectsError = ex.Message;
                Log(ex);
            }
            UpdateMentions();
        }

        void UpdateMentions()
        {
            int start;
            string query;
            if (_mentionPanel == null || !Mentions.Find(_input.Text, _input.CaretIndex, out start, out query)) { HideMentions(); return; }
            _mentionStart = start;
            _mentionRows.Children.Clear();
            _shown = new List<DbObject>();
            _mentionIndex = 0;

            if (_connection == null) MentionMessage("Connect first: select a database in Object Explorer, then click \"Use selection\".");
            else if (_objects == null) MentionMessage(_objectsError ?? "Loading the objects of " + _database + "…");
            else
            {
                int total;
                _shown = Mentions.Filter(_objects, query, 40, out total);
                if (_shown.Count == 0) MentionMessage(_objects.Count == 0 ? "This database has no tables, views, procedures or functions." : "Nothing matches \"" + query + "\".");
                else
                {
                    var p = P;
                    for (var i = 0; i < _shown.Count; i++) _mentionRows.Children.Add(MentionRow(_shown[i], i, p));
                    HighlightMention();
                }
                _mentionHint.Text = (_shown.Count == 0 ? "" : (total > _shown.Count ? "Showing " + _shown.Count + " of " + total + ". Keep typing to narrow.   " : total + (total == 1 ? " object.   " : " objects.   "))
                    + "↑↓ choose  ·  Enter or Tab inserts  ·  Esc closes");
            }
            _mentionHint.Visibility = _mentionHint.Text.Length == 0 ? Visibility.Collapsed : Visibility.Visible;
            _mentionPanel.Visibility = Visibility.Visible;
        }

        void MentionMessage(string text)
        {
            _mentionHint.Text = "";
            _mentionRows.Children.Add(new TextBlock { Text = text, Opacity = 0.7, Margin = new Thickness(10, 2, 10, 6), TextWrapping = TextWrapping.Wrap });
        }

        FrameworkElement MentionRow(DbObject o, int index, Palette p)
        {
            var kindColor = o.Kind == "Table" ? p.Accent : o.Kind == "View" ? p.Variable : o.Kind == "Procedure" ? p.Warn : p.Function;
            var row = new DockPanel { LastChildFill = true };
            row.Children.Add(Docked(new TextBlock { Text = o.Kind, FontSize = 11, Foreground = kindColor, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0) }, Dock.Right));
            var name = new StackPanel { Orientation = Orientation.Horizontal };
            name.Children.Add(new TextBlock { Text = o.Schema + ".", Opacity = 0.55 });
            name.Children.Add(new TextBlock { Text = o.Name, FontWeight = FontWeights.SemiBold });
            row.Children.Add(name);
            var card = new Border { Padding = new Thickness(10, 3, 10, 3), Cursor = Cursors.Hand, Child = row, Background = Brushes.Transparent, Tag = index };
            card.MouseEnter += (s, e) => { _mentionIndex = index; HighlightMention(); };
            card.MouseLeftButtonDown += (s, e) => { e.Handled = true; AcceptMention(index); };
            return card;
        }

        void HighlightMention()
        {
            for (var i = 0; i < _mentionRows.Children.Count; i++)
            {
                var row = _mentionRows.Children[i] as Border;
                if (row == null) continue;
                row.Background = i == _mentionIndex ? P.AccentSoft : Brushes.Transparent;
                if (i == _mentionIndex) row.BringIntoView();
            }
        }

        void HideMentions()
        {
            if (_mentionPanel != null) _mentionPanel.Visibility = Visibility.Collapsed;
        }

        void AcceptMention(int index)
        {
            if (index < 0 || index >= _shown.Count) return;
            var caret = _input.CaretIndex;
            _input.Select(_mentionStart, caret - _mentionStart); // replacing the selection keeps the undo history
            var insert = _shown[index].Mention + " ";
            _input.SelectedText = insert;
            _input.Select(_mentionStart + insert.Length, 0); // caret after the reference, nothing left highlighted
            HideMentions();
            _input.Focus();
        }

        // Arrow keys move through the list, Enter or Tab inserts. Returns true when the key was used.
        bool HandleMentionKey(KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Down:
                case Key.Up:
                    if (_shown.Count == 0) return false;
                    _mentionIndex = (_mentionIndex + (e.Key == Key.Down ? 1 : _shown.Count - 1)) % _shown.Count;
                    HighlightMention();
                    return true;
                case Key.Enter:
                case Key.Tab:
                    if (_shown.Count == 0) { HideMentions(); return e.Key == Key.Tab; } // nothing to insert: Enter sends as usual
                    AcceptMention(_mentionIndex);
                    return true;
                case Key.Escape:
                    HideMentions();
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>Test hooks: type into the input box and press a key in it, as a person would.</summary>
        internal void SetInput(string text) { _input.Text = text; _input.CaretIndex = text.Length; }

        internal void PressKey(Key key)
        {
            var source = PresentationSource.FromVisual(_input);
            if (source != null) _input.RaiseEvent(new KeyEventArgs(Keyboard.PrimaryDevice, source, Environment.TickCount, key) { RoutedEvent = Keyboard.PreviewKeyDownEvent });
        }

        void OnInputKey(object sender, KeyEventArgs e)
        {
            if (_mentionPanel.Visibility == Visibility.Visible && HandleMentionKey(e)) { e.Handled = true; return; }
            if (e.Key == Key.Enter && Keyboard.Modifiers == ModifierKeys.None) // Shift+Enter makes a new line
            {
                e.Handled = true;
                if (_cancel == null) Send();
            }
            else if (e.Key == Key.Escape && _cancel != null) { e.Handled = true; _cancel.Cancel(); }
        }

        bool PasteImage()
        {
            try
            {
                if (!Clipboard.ContainsImage()) return false;
                Attach(Clipboard.GetImage());
                return true;
            }
            catch (System.Runtime.InteropServices.ExternalException) { return false; } // clipboard held by another program: fall back to a normal paste
        }

        void PickImage()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog { Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp;*.gif", Multiselect = true };
            if (dialog.ShowDialog() == true) foreach (var file in dialog.FileNames) AttachFile(file);
        }

        void AttachFile(string file)
        {
            try
            {
                using (var stream = File.OpenRead(file))
                    Attach(BitmapFrame.Create(stream, BitmapCreateOptions.None, BitmapCacheOption.OnLoad));
            }
            catch (Exception e) when (e is IOException || e is NotSupportedException || e is UnauthorizedAccessException || e is FileFormatException)
            {
                AddNote("Could not read " + Path.GetFileName(file) + " as an image.");
            }
        }

        void Attach(BitmapSource image)
        {
            if (image == null || _images.Count >= 4) return;
            var longest = Math.Max(image.PixelWidth, image.PixelHeight);
            if (longest > 2000) image = new TransformedBitmap(image, new ScaleTransform(2000.0 / longest, 2000.0 / longest)); // larger adds cost, not legibility
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(image));
            byte[] png;
            using (var memory = new MemoryStream()) { encoder.Save(memory); png = memory.ToArray(); }
            _images.Add(png);

            var chip = new DockPanel { Margin = new Thickness(0, 0, 8, 4) };
            var remove = MakeButton("✕", null, small: true, toolTip: "Remove this image");
            AutomationProperties.SetName(remove, "Remove image");
            remove.Click += (s, e) => { _images.Remove(png); _attachments.Children.Remove(chip); };
            chip.Children.Add(Docked(remove, Dock.Right));
            chip.Children.Add(new Image { Source = image, Height = 44, Stretch = Stretch.Uniform });
            _attachments.Children.Add(chip);
            _input.Focus();
        }

        static BitmapSource Decode(byte[] png)
        {
            using (var memory = new MemoryStream(png))
                return BitmapFrame.Create(memory, BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
        }

        // ------------------------------------------------------------------ small helpers

        // Runs now and again whenever the theme (our Background) changes, so colours follow light and dark themes.
        void Paint(Action apply)
        {
            apply();
            _painters.Add(apply);
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == BackgroundProperty && _painters != null) foreach (var paint in _painters.ToArray()) paint();
        }

        // Adds content and keeps the newest line in view, unless the user has scrolled up to read.
        void Follow(Action add)
        {
            var atEnd = _scroll.VerticalOffset >= _scroll.ScrollableHeight - 60;
            add();
            if (atEnd) _scroll.ScrollToEnd();
        }

        // The transcript scrolls as one page; a result grid takes the wheel only while it still has rows to show.
        void OnWheel(object sender, MouseWheelEventArgs e)
        {
            for (var node = e.OriginalSource as DependencyObject; node != null && node != _scroll; node = node is Visual ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node))
            {
                var inner = node as ScrollViewer;
                if (inner != null && inner.TemplatedParent is DataGrid && (e.Delta < 0 ? inner.VerticalOffset < inner.ScrollableHeight : inner.VerticalOffset > 0)) return;
            }
            _scroll.ScrollToVerticalOffset(_scroll.VerticalOffset - e.Delta / 2.0);
            e.Handled = true;
        }

        void FollowText(Control control) => control.SetBinding(ForegroundProperty, new Binding("Foreground") { Source = this });

        TextBox PlainText(string text)
        {
            var box = new TextBox { Text = text, IsReadOnly = true, TextWrapping = TextWrapping.Wrap, BorderThickness = new Thickness(0), Background = Brushes.Transparent, Padding = new Thickness(0), Margin = new Thickness(-2, 2, 0, 2) };
            FollowText(box);
            return box;
        }

        TextBox Colored(TextBox box, Func<Palette, Brush> color)
        {
            BindingOperations.ClearBinding(box, ForegroundProperty);
            Paint(() => box.Foreground = color(P));
            return box;
        }

        Button MakeButton(string text, Action click, bool primary = false, bool small = false, string toolTip = null)
        {
            var button = new Button
            {
                Content = text, Template = FlatButton, Cursor = Cursors.Hand, ToolTip = toolTip,
                Padding = small ? new Thickness(7, 2, 7, 2) : new Thickness(11, 4, 11, 4),
                Margin = new Thickness(small ? 2 : 8, 0, 0, 0), FontSize = small ? 11.5 : 12.5,
                VerticalAlignment = VerticalAlignment.Center, BorderThickness = new Thickness(small ? 0 : 1), Background = Brushes.Transparent,
            };
            if (primary)
            {
                button.Foreground = Brushes.White;
                button.FontWeight = FontWeights.SemiBold;
                Paint(() => { button.Background = P.Accent; button.BorderBrush = P.Accent; });
            }
            else
            {
                FollowText(button);
                Paint(() => button.BorderBrush = P.Line);
            }
            if (click != null) button.Click += (s, e) => click();
            return button;
        }

        static T Docked<T>(T element, Dock dock) where T : UIElement
        {
            DockPanel.SetDock(element, dock);
            return element;
        }

        static void Log(Exception e)
        {
            try
            {
                var dir = Path.Combine(Path.GetDirectoryName(SettingsFile), "logs");
                Directory.CreateDirectory(dir);
                File.AppendAllText(Path.Combine(dir, "pane.log"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " " + e + Environment.NewLine);
            }
            catch (IOException) { }
        }

        static string ReadSetting()
        {
            try { return File.Exists(SettingsFile) ? File.ReadAllText(SettingsFile).Trim() : ""; }
            catch (IOException) { return ""; }
        }

        static void WriteSetting(string value)
        {
            try { Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile)); File.WriteAllText(SettingsFile, value); }
            catch (IOException) { } // the choice still applies to this session
        }
    }
}
