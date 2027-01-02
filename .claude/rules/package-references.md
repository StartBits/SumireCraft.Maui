---
paths:
  - "**/Directory.Packages.props"
  - "**/Directory.Build.props"
  - "**/*.csproj"
---

# Package references

Package versions are centrally managed in `Directory.Packages.props`; never put a `Version`
attribute on a `PackageReference`. There are three: the root's, for everything, and
`tests/Directory.Packages.props` and `samples/Directory.Packages.props`, which each take in the
root's and add the packages only the tests, or only the sample, use. A package that anything else
uses too goes in the root's. The other two only add: they never update or remove a version the
root's names, which would have the tests or the sample run against something other than what is
published, with no release to show for it.

- **`dotnet add package` rewrites `Directory.Packages.props` wholesale**: blank lines go, line
  endings turn to CRLF, and the new `PackageVersion` lands in the first group whatever its label.
  `.claude/settings.json` denies it to Claude Code. Add the `PackageVersion` line by hand, in the
  right group of the right file, and a `PackageReference` without a `Version` to the project.
- **`CentralPackageTransitivePinningEnabled` must stay `false`.** Turning it on promotes
  build-time-only packages such as `Microsoft.Maui.Resizetizer` (`PrivateAssets="all"`) into real
  package dependencies in the generated `.nuspec`.

Adding or raising a package is the maintainer's word, and raising one in the root's file is a
release (*Security* and *Git workflow* in `CLAUDE.md`).
