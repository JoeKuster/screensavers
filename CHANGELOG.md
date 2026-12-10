# Changelog

## Nexus Particles 1.2.0

- First stable distribution under Zero-Clause BSD.
- Ships a Windows x64 ZIP, SHA-256 checksum, installation instructions, and a script that fetches the required SDK libraries from Microsoft's NuGet feed.
- Adds a Windows release workflow that compiles the saver, tests the packaged setup and hosted preview, and attaches the verified ZIP and checksum to the release.

## Nexus Particles 1.1.0

- Draws on the display's animation clock rather than at a fixed 30 Hz.
- Preserves the original drift speed and dark particle effects.
- Uses logical-resolution software rendering to reduce high-DPI compositing cost.
- First GitHub snapshot, with screenshots and portable build instructions. The executable is an unsigned Windows x64 build; dependencies are obtained separately.
