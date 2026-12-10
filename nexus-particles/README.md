# Nexus Particles

Nexus is a Windows screen saver adapted from the particle background of Joe Kuster's Personal Portal. It keeps the original palette, node density, gradient connections, traveling pulses, and synthwave background layers. The screen saver uses the display's animation clock instead of the Portal's 30-frame-per-second cap. It renders in software and lets Windows scale the scene on high-DPI displays. Fine edges may appear slightly softer at high scaling. It respects Windows' reduced-motion preference as exposed by WebView2.

## Requirements

- Windows 11 x64 or Windows 11 Arm64 with x64 app emulation. The 1.1 preview was exercised on Windows 11 Arm64. The current release's automated build and hosted-preview check run on Windows Server x64.
- Windows .NET Framework 4.8 or newer (not the modern `dotnet` runtime).
- [Microsoft Edge WebView2 Evergreen Runtime](https://developer.microsoft.com/en-us/microsoft-edge/webview2/).
- The Core and WinForms .NET Framework assemblies and x64 `WebView2Loader.dll` from the [Microsoft.Web.WebView2 1.0.3240.44 SDK](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.3240.44). Get the project-specific SDK libraries using the setup script or the manual steps in the installation guide.

## Install or try it

Download the [latest stable Windows ZIP and SHA-256 checksum](https://github.com/JoeKuster/screensavers/releases/latest) and follow [the installation guide](INSTALL.md).

## Build from source

Run from `nexus-particles` on Windows with Python 3.10 or newer. Obtain the SDK as described in the installation guide. The same setup script can prepare a clean SDK folder for the compiler. The Windows .NET Framework compiler at `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe` builds an x64 WinForms executable with the `.scr` extension.

```powershell
.\Get-WebView2Sdk.ps1 -Destination .\sdk
python .\build.py --sdk .\sdk --out .\out
```

`out` must not already exist. The builder does not fetch dependencies, sign the result, or change any Windows settings. It also accepts a folder containing the three trusted SDK DLLs directly. `src/NexusSaver.cs` is the WinForms host; `src/scene.html` contains the CSS and Canvas animation compiled into it. No Portal checkout, account, fonts, or image downloads are needed.

## Test and troubleshoot

```powershell
node .\tests\test-cadence.cjs .\src\scene.html
```

The Node.js test needs no npm packages. It checks redraw cadence at 30/60/90/120 Hz, time-based movement, recovery after a missed frame, visibility changes, and reduced motion. For a Windows smoke test, preview the compiled `.scr` in Screen Saver Settings, then test full-screen dismissal and let an idle timer complete on a test machine. The host supports `/s` (full-screen), `/p HWND` (hosted preview), and `/c` (information dialog).

If the preview is blank, check the Evergreen Runtime, keep the SDK DLLs beside the executable, and confirm the loader architecture. Initialization failures can be logged locally in `%LOCALAPPDATA%\NexusScreensaver\last-error.txt`; that directory also holds a dedicated WebView2 profile. The embedded page makes no network requests. WebView2 and its updater are separate Microsoft components with their own behavior and terms.
