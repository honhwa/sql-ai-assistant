# Third-party notices

SQL AI Assistant uses the components below. Licenses were read from each package's NuGet metadata on 2026-11-11.
This file lists what is used and under which license. It is not legal advice.

## Shipped with the MCP server (`%LOCALAPPDATA%\SqlClaudeAgent\`)

| Component | Version | License |
|---|---|---|
| ModelContextProtocol (C# SDK) | 2.2.0 | Apache-2.0 |
| Microsoft.Data.SqlClient | 7.0.3 | MIT |
| Microsoft.SqlServer.TransactSql.ScriptDom | 180.107.0 | MIT |
| Microsoft.Extensions.Hosting and its dependencies | 10.0.12 | MIT |

Apache-2.0 and MIT both allow commercial distribution. They require that the license text and copyright notices
travel with the binaries, so a distributed package must include the license files of these components.

## Used by the SSMS extension

| Component | How it is used | License |
|---|---|---|
| Newtonsoft.Json | Loaded from SSMS's own copy at run time; not shipped in the VSIX | MIT |
| Microsoft.VisualStudio.SDK 17.14, Microsoft.VSSDK.BuildTools 17.14 | Build-time reference assemblies and tooling; not shipped | Microsoft license (LICENSE.txt in each package) |
| SqlWorkbench.Interfaces, Microsoft.SqlServer.ConnectionInfo | Referenced from the user's SSMS install; never shipped | Part of SSMS |

## Required on the user's machine, not distributed by this project

- **Claude Code** (Anthropic). The assistant starts the user's own installed `claude` with the user's own login.
  Use of Claude Code and of the user's Claude subscription or API key is governed by Anthropic's terms. "Claude" is
  a trademark of Anthropic; this product is named SQL AI Assistant and is not an Anthropic product.
- **Ollama** (MIT), only for the local AI option. Each model you download has its own license.
- **SQL Server Management Studio 22** (Microsoft) and the **.NET 10 runtime**.
