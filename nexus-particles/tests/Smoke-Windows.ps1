[CmdletBinding()]
param(
    [Parameter(Mandatory)]
    [string] $Saver,

    [Parameter(Mandatory)]
    [string] $Version
)

$ErrorActionPreference = 'Stop'
$saverPath = (Resolve-Path -LiteralPath $Saver).ProviderPath
if ([Diagnostics.FileVersionInfo]::GetVersionInfo($saverPath).FileVersion -ne "$Version.0") {
    throw "The screen saver must have file version $Version.0."
}

Add-Type -AssemblyName System.Windows.Forms
Add-Type @'
using System;
using System.Runtime.InteropServices;

public static class ScreenSaverPreview {
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr FindWindowEx(IntPtr parent, IntPtr after, IntPtr className, IntPtr title);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);

    public static bool ContainsChildFromProcess(IntPtr parent, uint processId) {
        IntPtr child = IntPtr.Zero;
        while ((child = FindWindowEx(parent, child, IntPtr.Zero, IntPtr.Zero)) != IntPtr.Zero) {
            uint owner;
            if (GetWindowThreadProcessId(child, out owner) != 0 && owner == processId) return true;
        }
        return false;
    }
}
'@

function Start-Saver([string] $Arguments) {
    $info = [Diagnostics.ProcessStartInfo]::new($saverPath, $Arguments)
    $info.UseShellExecute = $false
    return [Diagnostics.Process]::Start($info)
}

$invalid = Start-Saver '/p 0'
try {
    if (-not $invalid.WaitForExit(10000) -or $invalid.ExitCode -ne 2) {
        throw 'The screen saver did not reject an invalid preview handle.'
    }
}
finally {
    if (-not $invalid.HasExited) { $invalid.Kill() }
    $invalid.Dispose()
}

$parent = [Windows.Forms.Form]::new()
$parent.Text = 'Nexus Particles preview smoke test'
$child = $null
$logPath = Join-Path $env:LOCALAPPDATA 'NexusScreensaver/last-error.txt'
$start = [DateTime]::UtcNow

try {
    $parent.Show()
    $handle = $parent.Handle
    $child = Start-Saver "/p $($handle.ToInt64())"
    $clock = [Diagnostics.Stopwatch]::StartNew()
    $attached = $false
    do {
        [Windows.Forms.Application]::DoEvents()
        if ($child.HasExited) {
            throw "The screen saver exited during preview with code $($child.ExitCode)."
        }
        $attached = [ScreenSaverPreview]::ContainsChildFromProcess($handle, $child.Id)
        Start-Sleep -Milliseconds 100
    } while ($clock.Elapsed.TotalSeconds -lt 18)

    if (-not $attached) { throw 'The screen saver did not attach to the preview host.' }
    $parent.Close()
    if (-not $child.WaitForExit(10000) -or $child.ExitCode -ne 0) {
        throw 'The screen saver did not exit cleanly when the preview host closed.'
    }
    Write-Output 'Windows smoke test passed: version, invalid handle, hosted preview and shutdown.'
}
finally {
    $parent.Dispose()
    if ($child) {
        if (-not $child.HasExited) { $child.Kill() }
        $child.Dispose()
    }
    if ((Test-Path -LiteralPath $logPath) -and (Get-Item -LiteralPath $logPath).LastWriteTimeUtc -gt $start) {
        $diagnostic = Get-Content -LiteralPath $logPath -Raw
        throw "The screen saver logged a renderer error: $diagnostic"
    }
}
