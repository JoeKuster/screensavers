# Provenance and third-party notices

## Nexus Particles scene

The rendering code, theme colors and CSS effects in `nexus-particles/src/scene.html` were adapted from Joe Kuster's Personal Portal background at upstream commit `cfd8190ddfafbdc3702e371143eefea051172159`. The relevant inputs were the Portal's atmosphere renderer, stylesheet and background markup. Only the offline particle scene was imported, not any page UI, portal data, service integrations, fonts, or other themes. The saver uses the current display clock and skips unnecessary distance calculations for unlinked pairs.

The screenshots are captures of this scene at two points in its animation. No active open-source license is supplied for this repository. Public reuse and redistribution of the project code and imagery are pending rights and license clearance as described in [the publication checklist](docs/PUBLICATION.md).

## Microsoft Edge WebView2

The Windows host uses [Microsoft Edge WebView2](https://learn.microsoft.com/en-us/microsoft-edge/webview2/) from the [Microsoft.Web.WebView2 1.0.3240.44 NuGet SDK](https://www.nuget.org/packages/Microsoft.Web.WebView2/1.0.3240.44) and the [Evergreen Runtime](https://developer.microsoft.com/en-us/microsoft-edge/webview2/). Microsoft licenses the SDK and runtime under their respective terms. The Git tree and release executable do not include Microsoft libraries or a copy of the runtime. The user obtains those components separately from Microsoft. Microsoft and Windows are Microsoft trademarks; this is not a Microsoft product.
