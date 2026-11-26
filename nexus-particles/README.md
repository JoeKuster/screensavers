# Nexus Particles

Nexus is a Windows screen saver adapted from the particle background of Joe Kuster's Personal Portal. It keeps the original palette, node density, gradient connections, traveling pulses, and synthwave background layers. The screen saver uses the display's animation clock instead of the Portal's 30-frame-per-second cap. It renders in software and lets Windows scale the scene on high-DPI displays. Fine edges may appear slightly softer at high scaling. It respects Windows' reduced-motion preference as exposed by WebView2.

## Requirements

- Windows 11 x64 or Windows 11 Arm64 with x64 app emulation. The 1.1 build was exercised on Windows 11 Arm64. Other configurations are not in the tested matrix.
- Windows .NET Framework 4.8 or newer (not the modern `dotnet` runtime).
- [Microsoft Edge WebView2 Evergreen Runtime](https://developer.microsoft.com/en-us/microsoft-edge/webview2/).
- The Core and WinForms .NET Framework assemblies and x64 `WebView2Loader.dll` from the [Microsoft.Web.WebView2 1.0.3240.44 SDK](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.3240.44). The SDK libraries are not bundled in the GitHub download; the Evergreen Runtime alone does not supply these libraries to the `.scr`.

## Install or try it

1. Download `Nexus.Particles.scr` and `SHA256SUMS.txt` from the [1.1.0 release](https://github.com/JoeKuster/screensavers/releases/tag/nexus-particles-v1.1.0). GitHub changes the spaces in the original filename to periods. Compare `Get-FileHash -Algorithm SHA256 '.\Nexus.Particles.scr'` in PowerShell to the posted hash; the original filename in the checksum file does not affect the hash. You can keep GitHub's filename or rename the download to `Nexus Particles.scr`. A matching hash checks file integrity, not publisher identity. The current build is unsigned; leave security warnings and application policies in place.
2. Place the `.scr` in a permanent local folder. Download the SDK package from NuGet, then open a copy of the `.nupkg` as a ZIP and extract it. Put `Microsoft.Web.WebView2.Core.dll`, `Microsoft.Web.WebView2.WinForms.dll` (under `lib/net462`, or `lib/net45` for that layout), and `runtimes/win-x64/native/WebView2Loader.dll` next to the `.scr`. Use the **x64** loader even on Arm64. With Python and a checkout, `python .\build.py --sdk 'C:\path\to\unpacked-sdk' --out 'C:\path\to\saver-folder' --dependencies-only` copies those files without replacing existing ones.
3. To try it, run the `.scr` or use its **Test** context-menu option. To select it as your screen saver, use **Install** from the `.scr` context menu on a machine that allows it, then confirm the desired timeout in **Change screen saver**. Leave the sign-in option according to your preference. Keep the `.scr` and the DLLs together; do not move just the `.scr` into a Windows system directory.
4. Mouse or keyboard activity dismisses full-screen mode. To remove it, choose another screen saver or **(None)** in **Change screen saver**, then remove your copy of the folder. The saver does not manage inactivity, lock, display sleep, or Windows policy.

## Build from source

Run from `nexus-particles` on Windows with Python 3.10 or newer. Obtain the SDK as above. The Windows .NET Framework compiler at `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe` builds an x64 WinForms executable with the `.scr` extension.

```powershell
python .\build.py --sdk 'C:\path\to\unpacked-sdk' --out .\out
```

`out` must not already exist. The builder does not fetch dependencies, sign the result, or change any Windows settings. It also accepts a folder containing the three trusted SDK DLLs directly. `src/NexusSaver.cs` is the WinForms host; `src/scene.html` contains the CSS and Canvas animation compiled into it. No Portal checkout, account, fonts, or image downloads are needed.

## Test and troubleshoot

```powershell
node .\tests\test-cadence.cjs .\src\scene.html
```

The Node.js test needs no npm packages. It checks redraw cadence at 30/60/90/120 Hz, time-based movement, recovery after a missed frame, visibility changes, and reduced motion. For a Windows smoke test, preview the compiled `.scr` in Screen Saver Settings, then test full-screen dismissal and let an idle timer complete on a test machine. The host supports `/s` (full-screen), `/p HWND` (hosted preview), and `/c` (information dialog).

If the preview is blank, check the Evergreen Runtime, keep the SDK DLLs beside the executable, and confirm the loader architecture. Initialization failures can be logged locally in `%LOCALAPPDATA%\NexusScreensaver\last-error.txt`; that directory also holds a dedicated WebView2 profile. The embedded page makes no network requests. WebView2 and its updater are separate Microsoft components with their own behavior and terms.
