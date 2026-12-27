# Starts the sample, opens "Press field", presses "Time thirty of each" through UI Automation (the
# mouse is not moved) and prints what the page says.
param([string]$Exe)
Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes
$A = [System.Windows.Automation.AutomationElement]
$scope = [System.Windows.Automation.TreeScope]::Descendants

function Find-Element($root, $property, $value, $seconds = 10) {
    $condition = New-Object System.Windows.Automation.PropertyCondition($property, $value)
    $until = (Get-Date).AddSeconds($seconds)
    do {
        $found = $root.FindFirst($scope, $condition)
        if ($found) { return $found }
        Start-Sleep -Milliseconds 300
    } while ((Get-Date) -lt $until)
    throw "not found: $value"
}

function Invoke-Element($element) {
    $pattern = $null
    if ($element.TryGetCurrentPattern([System.Windows.Automation.InvokePattern]::Pattern, [ref]$pattern)) { $pattern.Invoke(); return }
    if ($element.TryGetCurrentPattern([System.Windows.Automation.SelectionItemPattern]::Pattern, [ref]$pattern)) { $pattern.Select(); return }
    throw "cannot press: $($element.Current.Name)"
}

$process = Start-Process $Exe -PassThru
try {
    $until = (Get-Date).AddSeconds(20)
    while ($process.MainWindowHandle -eq 0 -and (Get-Date) -lt $until) { Start-Sleep -Milliseconds 300; $process.Refresh() }
    $window = $A::FromHandle($process.MainWindowHandle)
    Invoke-Element (Find-Element $window $A::AutomationIdProperty 'OK')
    Start-Sleep 1
    $name = Find-Element $window $A::NameProperty 'Press field'
    $walker = [System.Windows.Automation.TreeWalker]::ControlViewWalker
    while ($name.Current.ControlType -ne [System.Windows.Automation.ControlType]::ListItem) { $name = $walker.GetParent($name) }
    Invoke-Element $name
    Start-Sleep 2
    Invoke-Element (Find-Element $window $A::AutomationIdProperty 'Time')
    # Nothing is read while it measures: a search would take time from what is timed.
    Start-Sleep 40
    $until = (Get-Date).AddSeconds(90)
    do {
        if ($process.HasExited) { throw 'the application stopped' }
        try { $said = (Find-Element $window $A::AutomationIdProperty 'Times' 1).Current.Name } catch { $said = '' }
        if ($said -like 'done*') { break }
        Start-Sleep 8
    } while ((Get-Date) -lt $until)
    $said
}
finally {
    if (-not $process.HasExited) { [void]$process.CloseMainWindow(); if (-not $process.WaitForExit(5000)) { $process.Kill() } }
}
