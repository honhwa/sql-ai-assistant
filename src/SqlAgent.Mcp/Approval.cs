using System.Runtime.InteropServices;

namespace SqlAgent.Mcp;

/// <summary>The write gate: shows the exact SQL and waits for the user. Deny is the default button.</summary>
static class Approval
{
    [DllImport("user32.dll")]
    static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    const int SW_HIDE = 0;

    public static Task<bool> AskAsync(string sql, string server, string? database, string kinds, IReadOnlyList<string> warnings)
    {
        var answer = new TaskCompletionSource<bool>();
        var ui = new Thread(() =>
        {
            var approved = false;
            try
            {
                Application.SetHighDpiMode(HighDpiMode.SystemAware); // crisp text on scaled displays; a no-op after the first call
                Application.EnableVisualStyles();
                using var form = new Form
                {
                    Text = "Approve a change to your database",
                    Width = 820, Height = 560,
                    MinimumSize = new Size(520, 360),
                    TopMost = true,
                    StartPosition = FormStartPosition.CenterScreen,
                    Font = new Font("Segoe UI", 9),
                    ShowIcon = false,
                };
                var sqlBox = new TextBox
                {
                    Multiline = true, ReadOnly = true, WordWrap = true, // a wrapped line cannot hide a second statement far to the right
                    ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Fill,
                    Font = new Font("Consolas", 10),
                    BackColor = Color.White,
                    Text = sql.ReplaceLineEndings("\r\n"),
                };
                var header = new Label
                {
                    Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8),
                    Text = $"Server: {server}\r\nDatabase: {(string.IsNullOrEmpty(database) ? "(connection default)" : database)}\r\nStatements: {kinds}\r\n\r\nNothing runs unless you click Run.",
                };
                // A panel carries the colour so the band spans the dialog; an auto-sized label is only as wide as its text.
                var warningLabel = new Panel
                {
                    Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(8),
                    BackColor = Color.FromArgb(255, 244, 206), Visible = warnings.Count > 0,
                };
                warningLabel.Controls.Add(new Label
                {
                    AutoSize = true, ForeColor = Color.FromArgb(102, 60, 0), Location = new Point(8, 8), MaximumSize = new Size(780, 0),
                    Text = "Check before running:\r\n" + string.Join("\r\n", warnings.Select(w => "•  " + w)),
                });
                var run = new Button { Text = "Run", DialogResult = DialogResult.OK, Width = 110, Height = 30 };
                var deny = new Button { Text = "Deny", DialogResult = DialogResult.Cancel, Width = 110, Height = 30 };
                var buttons = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 46, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(4) };
                buttons.Controls.AddRange([deny, run]);
                form.Controls.AddRange([sqlBox, warningLabel, header, buttons]); // docked back to front: buttons, header, warnings, then the SQL fills the rest
                form.CancelButton = deny;
                form.ActiveControl = deny;
                // Claude Code starts MCP servers with a hidden-window flag, which Windows applies to the
                // process's first ShowWindow call. Spend that call here so ShowDialog really shows.
                ShowWindow(form.Handle, SW_HIDE);
                approved = form.ShowDialog() == DialogResult.OK;
            }
            catch
            {
                // no desktop to ask on means no write
            }
            Audit(approved, server, database, sql);
            answer.TrySetResult(approved);
        });
        ui.SetApartmentState(ApartmentState.STA); // WinForms needs an STA thread
        ui.IsBackground = true; // if the chat is stopped while the dialog is open, the dialog goes away with the server
        ui.Start();
        return answer.Task;
    }

    /// <summary>Every write request and the user's decision, kept on this machine only.</summary>
    static void Audit(bool approved, string server, string? database, string sql)
    {
        try
        {
            var dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SqlClaudeAgent", "logs");
            Directory.CreateDirectory(dir);
            File.AppendAllText(Path.Combine(dir, $"writes-{DateTime.Now:yyyy-MM}.log"),
                $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {(approved ? "APPROVED" : "DENIED")} server={server} database={database}\r\n    {sql.ReplaceLineEndings("\r\n    ")}\r\n");
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            // a full disk or locked file must not decide whether a write runs
        }
    }
}
