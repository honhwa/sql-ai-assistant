using System;
using System.ComponentModel.Design;
using System.Data.Common;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.SqlServer.Management.Common;
using Microsoft.SqlServer.Management.UI.VSIntegration.Editors;
using Microsoft.SqlServer.Management.UI.VSIntegration.ObjectExplorer;
using Microsoft.VisualStudio.Shell;
using Task = System.Threading.Tasks.Task;

namespace SqlAgent.Ssms
{
    [PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
    [Guid(PackageGuid)]
    [ProvideMenuResource("Menus.ctmenu", 1)]
    [ProvideToolWindow(typeof(ChatWindow), Style = VsDockStyle.MDI)]
    public sealed class SqlAgentPackage : AsyncPackage
    {
        public const string PackageGuid = "6f1d2c8a-3b47-4e9a-9d5c-71a2e0b4c3f8";
        static readonly Guid CommandSet = new Guid("a94e7b20-58c1-4d3f-8e62-0c7d9f1b2a64");
        const int OpenChatCommandId = 0x0100;

        protected override async Task InitializeAsync(CancellationToken cancellationToken, IProgress<ServiceProgressData> progress)
        {
            await JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);
            if (await GetServiceAsync(typeof(IMenuCommandService)) is OleMenuCommandService commands)
                commands.AddCommand(new MenuCommand(
                    (s, e) => JoinableTaskFactory.RunAsync(OpenChatAsync).FileAndForget("SqlAgent/OpenChat"),
                    new CommandID(CommandSet, OpenChatCommandId)));
        }

        async Task OpenChatAsync()
        {
            var window = (ChatWindow)await ShowToolWindowAsync(typeof(ChatWindow), 0, true, DisposalToken);
            await JoinableTaskFactory.SwitchToMainThreadAsync(DisposalToken);
            window.Chat.UseConnection(GetSelectedConnection());
        }

        /// <summary>Connection string and display label of the node selected in Object Explorer, or null.</summary>
        internal static Tuple<string, string> GetSelectedConnection()
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            if (!(GetGlobalService(typeof(IObjectExplorerService)) is IObjectExplorerService explorer)) return null;
            explorer.GetSelectedNodes(out var count, out var nodes);
            // shortcut: Entra (Azure AD) logins carry an access token that is not in ConnectionString; add token hand-off if those logins are needed
            if (count == 0 || !(nodes[0].Connection is SqlConnectionInfo info)) return null;

            var connectionString = new StringBuilder(info.ConnectionString);
            var database = Regex.Match(nodes[0].Context ?? "", @"Database\[@Name='((?:[^']|'')*)'\]").Groups[1].Value.Replace("''", "'");
            if (database.Length > 0)
                DbConnectionStringBuilder.AppendKeyValuePair(connectionString, "Initial Catalog", database); // SqlClient takes the last duplicate key
            return Tuple.Create(connectionString.ToString(), database.Length > 0 ? $"{info.ServerName} / {database}" : info.ServerName);
        }

        /// <summary>Opens a new query window (on the Object Explorer connection, like the New Query button) holding the SQL.</summary>
        internal static void OpenInQueryWindow(string sql)
        {
            ThreadHelper.ThrowIfNotOnUIThread();
            var dte = (EnvDTE.DTE)GetGlobalService(typeof(EnvDTE.DTE));
            var before = dte.ActiveDocument;
            if (GetGlobalService(typeof(IScriptFactory)) is IScriptFactory factory) factory.CreateNewBlankScript(ScriptType.Sql);
            else dte.ExecuteCommand("File.NewQuery");
            // Only type into a window that was really just opened: if the user cancelled the connection
            // prompt, the active document is still one of their own and must not be touched.
            var opened = dte.ActiveDocument;
            if (opened == null || ReferenceEquals(opened, before) || before != null && opened.FullName == before.FullName) return;
            (opened.Object("TextDocument") as EnvDTE.TextDocument)?.EndPoint.CreateEditPoint().Insert(sql);
        }
    }
}
