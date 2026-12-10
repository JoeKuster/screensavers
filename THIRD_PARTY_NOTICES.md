# Provenance and third-party notices

## Nexus Particles scene

The rendering code, theme colors and CSS effects in `nexus-particles/src/scene.html` were adapted from Joe Kuster's Personal Portal background at upstream commit `cfd8190ddfafbdc3702e371143eefea051172159`. The relevant inputs were the Portal's atmosphere renderer, stylesheet and background markup. Only the offline particle scene was imported, not any page UI, portal data, service integrations, fonts, or other themes. The saver uses the current display clock and skips unnecessary distance calculations for unlinked pairs.

The screenshots are captures of this scene at two points in its animation. Joe Kuster has cleared the adapted scene, source and screenshots for public reuse under the repository's [Zero-Clause BSD license](LICENSE).

## Microsoft Edge WebView2

The Windows host uses [Microsoft Edge WebView2](https://learn.microsoft.com/en-us/microsoft-edge/webview2/) from the [Microsoft.Web.WebView2 1.0.3240.44 NuGet SDK](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.3240.44) and the [Evergreen Runtime](https://developer.microsoft.com/en-us/microsoft-edge/webview2/). Microsoft licenses the SDK and runtime under their respective terms. The repository and release ZIP contain the project's code and packaging materials. The included setup script downloads the three SDK libraries from the pinned Microsoft package on NuGet. Obtain the Evergreen Runtime from Microsoft separately. Microsoft's terms govern those downloads. Microsoft and Windows are Microsoft trademarks; this is not a Microsoft product.
