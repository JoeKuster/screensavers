# Install Nexus Particles on Windows

You need Windows 11 with x64 support (including Windows 11 Arm64 with x64 emulation), .NET Framework 4.8 or later, and the [Microsoft Edge WebView2 Evergreen Runtime](https://developer.microsoft.com/en-us/microsoft-edge/webview2/). If the runtime is missing, install it from Microsoft.

1. Download the Windows ZIP and `SHA256SUMS.txt` from the [GitHub Releases page](https://github.com/JoeKuster/screensavers/releases/latest). From the download directory, run this PowerShell command with the name of your ZIP and compare the result with the entry in `SHA256SUMS.txt`.

   ```powershell
   Get-FileHash -Algorithm SHA256 '.\Nexus-Particles-1.2.0-win-x64.zip'
   ```

2. Extract the ZIP to a permanent local folder you own, such as a folder under `%LOCALAPPDATA%`. Open PowerShell in that folder. The program and setup script are unsigned. Windows SmartScreen, Smart App Control, PowerShell execution policy, or organizational policy may warn or block execution. Follow your device's policy. The checksum verifies the ZIP against the published release.

3. Run this command in the extracted folder to obtain the three SDK libraries directly from Microsoft's NuGet feed and verify their SHA-256 hashes.

   ```powershell
   .\Get-WebView2Sdk.ps1 -Destination .
   ```

   For manual setup, get the [Microsoft.Web.WebView2 1.0.3240.44 SDK package](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.3240.44) and extract the `.nupkg` as a ZIP. Copy `Microsoft.Web.WebView2.Core.dll` and `Microsoft.Web.WebView2.WinForms.dll` from `lib/net462` (or `lib/net45` if the package uses that layout), plus `runtimes/win-x64/native/WebView2Loader.dll` into the same folder as `Nexus Particles.scr`. Use the x64 loader on both architectures.

4. To try the saver, use its **Test** context-menu command or open the `.scr`. To select it as your screen saver, right-click **Nexus Particles.scr**, choose **Show more options** if needed, then choose **Install**. Review your timeout and sign-in choices in **Screen Saver Settings**. Keep the saver and the SDK libraries in that folder. Full-screen mode exits on keyboard or mouse input.

5. To remove the saver, select a different saver or **(None)** in Screen Saver Settings, then delete the folder. If you also want to remove its local WebView2 profile and diagnostic log, delete `%LOCALAPPDATA%\NexusScreensaver` while the saver is closed.

If preview fails, confirm the runtime and the three SDK files are present. Initialization errors may be recorded in `%LOCALAPPDATA%\NexusScreensaver\last-error.txt`.
