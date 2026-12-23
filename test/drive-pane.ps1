# Test helper: drives the SQL AI Assistant pane in a running SSMS through UI Automation
# (synthetic mouse/keyboard input does not reach SSMS's WPF surfaces).
# Usage: powershell -File drive-pane.ps1 [-UseSelection] [-Ask "question"]
# Open the pane first (Tools > SQL AI Assistant). To test the pane without SSMS, use test/PaneHarness instead.
param([switch]$UseSelection, [string]$Ask)
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
$A = [System.Windows.Automation.AutomationElement]
$ssms = Get-Process Ssms -ErrorAction Stop | Select-Object -First 1
$root = $A::FromHandle($ssms.MainWindowHandle)

function Find-Named([string]$name, $type) {
    $cond = New-Object System.Windows.Automation.AndCondition(
        (New-Object System.Windows.Automation.PropertyCondition($A::ControlTypeProperty, $type)),
        (New-Object System.Windows.Automation.PropertyCondition($A::NameProperty, $name)))
    $e = $root.FindFirst([System.Windows.Automation.TreeScope]::Descendants, $cond)
    if (-not $e) { throw "'$name' not found. Is the SQL AI Assistant tab open?" }
    $e
}

if ($UseSelection) {
    (Find-Named 'Use selection' ([System.Windows.Automation.ControlType]::Button)).GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
    Start-Sleep -Milliseconds 500
}
if ($Ask) {
    (Find-Named 'Message' ([System.Windows.Automation.ControlType]::Edit)).GetCurrentPattern([System.Windows.Automation.ValuePattern]::Pattern).SetValue($Ask)
    (Find-Named 'Send' ([System.Windows.Automation.ControlType]::Button)).GetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern).Invoke()
}
'ok'
