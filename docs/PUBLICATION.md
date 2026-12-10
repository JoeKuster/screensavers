# Release process

Joe Kuster approved the public release of the repository and cleared the Portal-derived scene and artwork under [Zero-Clause BSD](../LICENSE). See the [third-party notices](../THIRD_PARTY_NOTICES.md) for source provenance and Microsoft dependency terms.

## Build and publish

1. Update `nexus-particles/VERSION`, the Windows assembly and file versions in `nexus-particles/src/NexusSaver.cs`, the install command example, and `CHANGELOG.md`.
2. Open a pull request and wait for [Nexus Particles CI](../.github/workflows/nexus-particles.yml). It checks animation cadence, builds the saver on a Windows x64 runner, verifies ZIP contents and checksum, exercises repeat SDK setup, and runs the hosted-preview and exit smoke test. Review the artifacts and Windows test output before merging.
3. Merging to `main` builds and validates the merge commit before publishing an absent version tag as a stable GitHub release. The release job has repository-content write access. The build and test job has read-only access. The workflow can also be run manually from `main`. Use a new version for a corrected release.
4. Verify the stable tag points to the reviewed commit. Check the release ZIP and `SHA256SUMS.txt`. GitHub uploads the two files before publishing the release.

## Interactive Windows checks

For changes to install or render behavior, run the [install and removal guide](../nexus-particles/INSTALL.md) on a fresh Windows 11 x64 desktop and on Windows 11 Arm64 using x64 emulation. Confirm Windows Settings preview, idle launch, input dismissal, high DPI, multiple monitors, and reduced motion. Record the OS and architecture tested. GitHub's automated hosted-preview check runs on Windows Server x64. The 1.1.0 preview was previously exercised on Windows 11 Arm64.

## Signing and dependencies

The stable GitHub distribution is unsigned. Authenticode signing would establish a verified publisher identity. Microsoft SmartScreen reputation can take time to build, and Windows or device policy may block execution. See [Microsoft's signing and reputation guidance](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/smartscreen-reputation).

The release ZIP contains only project files. The setup script retrieves the Microsoft WebView2 SDK libraries directly from NuGet, and users obtain the runtime from Microsoft. Keep those SDK and runtime terms with the provenance record when changing dependencies.
