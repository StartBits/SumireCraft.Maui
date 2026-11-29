---
paths:
  - "**/Directory.Packages.props"
  - "**/Directory.Build.props"
  - "**/*.csproj"
---

# Package references

Package versions are centrally managed in `Directory.Packages.props`; never put a `Version`
attribute on a `PackageReference`.

- **`dotnet add package` rewrites `Directory.Packages.props` wholesale**: blank lines go, line
  endings turn to CRLF, and the new `PackageVersion` lands in the first group whatever its label.
  `.claude/settings.json` denies it to Claude Code. Add the `PackageVersion` line by hand, in the
  right group, and a `PackageReference` without a `Version` to the project.
- **`CentralPackageTransitivePinningEnabled` must stay `false`.** Turning it on promotes
  build-time-only packages such as `Microsoft.Maui.Resizetizer` (`PrivateAssets="all"`) into real
  package dependencies in the generated `.nuspec`.

Adding or raising a package is the maintainer's word, and raising one is a release
(*Security* and *Git workflow* in `CLAUDE.md`).
