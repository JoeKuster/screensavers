# Public release checklist

**Current state: private distribution only.** The source and screenshots are prepared for a later public release. Changing visibility or granting a public license is a separate decision.

- [ ] **Clear rights and choose a license.** The Canvas and CSS scene was adapted from the author's private Personal Portal. Record clearance of rights to the imported code and artwork, including screenshots, before adding a root `LICENSE`. MIT is a suggested permissive option if the owner wants broad reuse; no license is granted by this suggestion. See [provenance and third-party notices](../THIRD_PARTY_NOTICES.md).
- [ ] **Decide on vendor files.** The current download includes no Microsoft binaries. Keep using Microsoft-hosted SDK/runtime downloads, or verify the exact redistribution grant and required notices before changing the package contents.
- [ ] **Decide how to sign releases.** The current `.scr` is unsigned. If distributing to the public, decide whether to obtain and use a public Authenticode signing identity; document the actual signing status and Windows reputation caveats either way.
- [ ] **Exercise the public install path.** Use fresh Windows x64 and Arm64 VMs, obtain dependencies from Microsoft, verify the checksum, test installation without elevation, preview, idle launch, keyboard/mouse dismissal, and removal. Check scaling, multi-monitor mode, and reduced motion. The prior Windows smoke test was on Arm64; do not equate it with a clean-machine matrix.
- [ ] **Review everything that will become public.** Inspect complete Git history, release assets, screenshots and image metadata, author addresses, repository settings, and links for private or personal information. Commit the final license and publish release notes/checksums from the reviewed source.
- [ ] **Approve the visibility change explicitly.** Confirm that existing private issues, discussions, release assets and code history are suitable to expose. Only then change visibility.
