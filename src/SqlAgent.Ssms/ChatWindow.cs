using System.Runtime.InteropServices;
using Microsoft.VisualStudio.PlatformUI;
using Microsoft.VisualStudio.Shell;

namespace SqlAgent.Ssms
{
    /// <summary>The SSMS document tab that hosts the chat. Everything SSMS-specific is handed to the chat through PaneHost.</summary>
    [Guid("b3f6e2a1-7c49-4d8e-a05f-1e2d3c4b5a69")]
    public sealed class ChatWindow : ToolWindowPane
    {
        public ChatControl Chat { get; }

        public ChatWindow() : base(null)
        {
            Caption = "SQL AI Assistant";
            PaneHost.BackgroundKey = EnvironmentColors.ToolWindowBackgroundBrushKey;
            PaneHost.TextKey = EnvironmentColors.ToolWindowTextBrushKey;
            PaneHost.ComboBoxStyleKey = VsResourceKeys.ComboBoxStyleKey;
            PaneHost.SelectedConnection = () =>
            {
                ThreadHelper.ThrowIfNotOnUIThread();
                return SqlAgentPackage.GetSelectedConnection();
            };
            PaneHost.OpenInQueryWindow = sql =>
            {
                ThreadHelper.ThrowIfNotOnUIThread();
                SqlAgentPackage.OpenInQueryWindow(sql);
            };
            Content = Chat = new ChatControl();
            // SSMS's own scroll bar look for every scroll bar in the pane, so they match the light or dark theme
            if (Chat.TryFindResource(VsResourceKeys.ScrollBarStyleKey) is System.Windows.Style scrollBar)
                Chat.Resources[typeof(System.Windows.Controls.Primitives.ScrollBar)] = scrollBar;
        }
    }
}
