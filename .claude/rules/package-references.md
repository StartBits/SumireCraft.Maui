---
paths:
  - "**/Directory.Packages.props"
  - "**/Directory.Build.props"
  - "**/*.csproj"
---

# Package references

Package versions are centrally managed in `Directory.Packages.props`; never put a `Version`
attribute on a `PackageReference`. There are two: the root's, for everything, and
`tests/Directory.Packages.props`, which takes in the root's and adds the packages only the tests
use. A package that only the tests use goes in the second, and one that anything else uses too goes
in the root's. The second only adds: it never updates or removes a version the root's names, which
would have the tests run against something other than what is published, with no release to show
for it.

- **`dotnet add package` rewrites `Directory.Packages.props` wholesale**: blank lines go, line
  endings turn to CRLF, and the new `PackageVersion` lands in the first group whatever its label.
  `.claude/settings.json` denies it to Claude Code. Add the `PackageVersion` line by hand, in the
  right group of the right file, and a `PackageReference` without a `Version` to the project.
- **`CentralPackageTransitivePinningEnabled` must stay `false`.** Turning it on promotes
  build-time-only packages such as `Microsoft.Maui.Resizetizer` (`PrivateAssets="all"`) into real
  package dependencies in the generated `.nuspec`.

Adding or raising a package is the maintainer's word, and raising one in the root's file is a
release (*Security* and *Git workflow* in `CLAUDE.md`).
