<#
.SYNOPSIS
  Builds and installs SQL AI Assistant: the SQL MCP server, its Claude Code registration and the SSMS chat pane.

.PARAMETER Connection
  Connection string for using the tools from Claude Code in a terminal, for example
  "Server=localhost;Database=master;Integrated Security=true;TrustServerCertificate=true".
  Claude Code stores it in ~/.claude.json, so prefer Integrated Security over a password.
  The SSMS pane ignores this and uses whatever you select in Object Explorer.

.PARAMETER SkipSsms
  Install only the MCP server and the Claude Code registration.
#>
param([string]$Connection, [switch]$SkipSsms)
$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$dest = Join-Path $env:LOCALAPPDATA 'SqlClaudeAgent'

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) { throw 'The .NET 10 SDK is needed to build. Get it from https://dotnet.microsoft.com/download' }
$claude = Get-Command claude -ErrorAction SilentlyContinue
if (-not $claude -and -not (Test-Path "$env:USERPROFILE\.local\bin\claude.exe")) {
    Write-Warning 'Claude Code was not found. The assistant needs it: install it from https://claude.com/claude-code and run "claude" once to sign in.'
}

Write-Host "1/3 Publishing the MCP server to $dest"
dotnet publish "$root\src\SqlAgent.Mcp" -c Release -o $dest --nologo -v q
if ($LASTEXITCODE) { throw 'dotnet publish failed' }
& "$dest\SqlAgent.Mcp.exe" --self-test
if ($LASTEXITCODE) { throw 'MCP server self-test failed' }

if ($Connection) {
    Write-Host "2/3 Registering the 'sql' MCP server with Claude Code (user scope)"
    cmd /c 'claude mcp remove sql --scope user >nul 2>&1'
    claude mcp add sql --scope user -e "SQLAGENT_CONNECTION=$Connection" -- "$dest\SqlAgent.Mcp.exe"
    if ($LASTEXITCODE) { throw 'claude mcp add failed' }
} else {
    Write-Host '2/3 Skipped the Claude Code registration (no -Connection given)'
}

if ($SkipSsms) { return }
Write-Host '3/3 Building and installing the SSMS extension'
$vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
$ssms = & $vswhere -products * -prerelease -property installationPath |
    Where-Object { Test-Path "$_\Common7\IDE\SSMS.exe" } | Select-Object -First 1
if (-not $ssms) { throw 'SSMS 21 or 22 was not found' }
if (Get-Process Ssms -ErrorAction SilentlyContinue) { throw 'Close SSMS first (save your queries), then run this again.' }

& "$ssms\MSBuild\Current\Bin\MSBuild.exe" "$root\src\SqlAgent.Ssms\SqlAgent.Ssms.csproj" /restore /p:Configuration=Release "/p:SsmsIde=$ssms\Common7\IDE" /v:m /nologo /nowarn:MSB3277
if ($LASTEXITCODE) { throw 'VSIX build failed' }
$vsix = "$root\src\SqlAgent.Ssms\bin\Release\net48\SqlAgent.Ssms.vsix"
# Remove any earlier copy first; VSIXInstaller refuses to reinstall the same version. Fails harmlessly when absent.
Start-Process "$ssms\Common7\IDE\VSIXInstaller.exe" -ArgumentList '/q', '/u:SqlAgent.Ssms.2c7e9a14-6d3b-4f80-b1e5-93a0d8c4f217' -Wait
$installer = Start-Process "$ssms\Common7\IDE\VSIXInstaller.exe" -ArgumentList '/q', "`"$vsix`"" -Wait -PassThru
if ($installer.ExitCode) { throw "VSIXInstaller failed with exit code $($installer.ExitCode). See %TEMP%\dd_VSIXInstaller_*.log" }

Write-Host 'Done. Start SSMS, select a server or database in Object Explorer, then choose Tools > SQL AI Assistant.'
