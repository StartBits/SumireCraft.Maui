---
name: keeping-current
description: Updating what builds, tests and publishes SumireCraft.Maui -- the GitHub Actions, the .NET SDK, the packages in Directory.Packages.props -- and, when something needs it, the tools on the maintainer's machine (Appium and its drivers, the JDK, the Android SDK); and acting on a security advisory. Use when a newer version of any of them comes up, when Dependabot, audit.yml or an advisory names one, or when the maintainer asks to update. The rule it serves is *Security* in CLAUDE.md.
---

# Keeping tools current

`CLAUDE.md` holds the rule: nothing is taken on the day it comes out, an advisory counts only from
the sources it names, it skips the wait only when it reaches what the tool touches here, the fixed
version comes from the same publisher, and adding or raising anything is the maintainer's word. This is how each
kind of tool is kept current under it.

## The week's wait

What builds, tests and publishes the packages -- the GitHub Actions, the .NET SDK, the packages in
`Directory.Packages.props` -- follows its latest stable release a week after it appears. A version
published by someone who had taken over a package or an action is usually found and pulled within
days. The cooldown in `.github/dependabot.yml` does the same for the actions.

## An advisory

A security advisory skips the wait when it reaches something the tool touches here: what the
packages ship, the workflows that build and publish them, a port others can reach, or what runs on
the maintainer's machine. It counts only as `CLAUDE.md` says -- the GitHub Advisory Database, a
Dependabot alert or the publisher's own page, opened by Claude itself. The fixed version must come
from the same publisher, and skipping the wait is the maintainer's call.

Raising a version that `global.json` or the root `Directory.Packages.props` names is a release, so
it waits for the next release branch -- unless the advisory reaches what the packages ship or the
workflow that publishes them, which makes it a hotfix (the `releasing` skill). That holds for the
SDK and for every package there alike. The packages only the tests use are versioned in
`tests/Directory.Packages.props`, which is not a package path: raising one goes to `main` like any
change outside the packages.

## Each kind of tool

- **The .NET SDK.** One that Microsoft releases to fix such an advisory can go onto a machine
  without waiting, once the maintainer says so, since `global.json` rolls forward to it; raising
  the version `global.json` names is the release above. The docs site names the same SDK in its own
  `global.json` (step 7 of *A release* in the `releasing` skill).
  `global.json` rolls forward to the latest patch only (`latestPatch`), within one feature band
  such as 11.0.1xx, because a workload set belongs to a band: `latestFeature` would have
  `actions/setup-dotnet` install 11.0.200 the day it appears. Moving to a new band is a release
  that raises the workload set with it. A Visual Studio update that brings a new band may take the
  old one away (expected from 2026-11, when one took a whole major version away; not yet seen
  within a major). The band `global.json` names is then installed on its own, which is safe
  because it is not the band Visual Studio installs. The maintainer installs it by hand, with
  Microsoft's installer from the .NET download page; Claude names the version and where to get it,
  and runs no install script.
- **The .NET MAUI workloads.** `global.json` pins a workload set (`workloadVersion`), so CI and
  every machine build against the same Android, iOS, Mac Catalyst and Windows packs, whatever
  Visual Studio last installed. A machine without that set stops every build in this repository
  with `MSB4242` until it is installed. The maintainer installs it by hand, as an administrator;
  Claude names the command, and neither runs it nor raises its own rights to run it. It is run
  from inside the repository, so that `global.json` is read:
  `dotnet workload install maui-windows android ios maccatalyst` in an administrator's PowerShell,
  or `sudo TMPDIR=/tmp dotnet workload install maui` on the Mac. `dotnet workload search version`
  lists the sets for the SDK band, and nuget.org dates them
  (`Microsoft.NET.Workloads.<band>`, where set `11.0.100.1` is package version `11.100.1`). A
  set follows the week's wait and is raised as a release, like the SDK. Before raising one, pack
  and compare the packages' `lib/` folders with the last release's: a newer platform version
  there (`net10.0-android36.0` becoming `36.1`) is refused by an application whose SDK is older.
- **The Windows SDK projection.** `src/Directory.Build.props` holds the libraries' Windows target
  at `WindowsSdkPackageVersion` 10.0.19041.57, what the .NET 10 SDK uses, so that the package asks
  an application for no newer WinRT.Runtime than its SDK brings. It is an MSBuild property, not a
  `PackageVersion`, so neither Dependabot nor `audit.yml` sees it. It holds for `net10.0` alone,
  is not raised with the SDK, and goes when the packages stop targeting `net10.0`.
- **Packages in `Directory.Packages.props`.** Those in the root's are raised as a release, and those
  in `tests/`'s without one, as above; the `package-references` rule says how the files are edited.
  The minimum .NET MAUI version the packages ask for is a promise to app authors, not a tool, and
  is never raised for an advisory. Whether GitHub's dependency graph, and so Dependabot's alerts,
  reads `tests/Directory.Packages.props` as well as the root's is to be seen in its list of
  dependencies once the file is on `main`; until then, `audit.yml` is what hears of an advisory
  against the tests' packages.
- **The GitHub Actions.** Dependabot's weekly pull request, read as an outside change (the
  `releasing` and `outside-changes` skills); each new SHA is checked against its action's own
  repository, as *Security* in `CLAUDE.md` says.
- **Tools on the maintainer's machine** -- Appium and its drivers, the JDK, the Android SDK -- are
  not kept current: they are updated when something needs them, a Dependabot alert above all.
- **Appium and its drivers** are pinned in `tools/appium/`, and Dependabot's alerts read its
  lockfile. Most of what the drivers depend on is bundled inside each driver's own package
  (`inBundle` in the lockfile), and the alerts count those too (seen 2026-11-29). GitHub mails an
  alert only when it is new and critical or high, and only to someone watching the repository for
  security alerts (GitHub Docs, read 2026-12-06), so `audit.yml` also runs `npm audit` on the
  lockfile once a week and fails on a high or critical one; a moderate one is read in the
  Security tab or in Dependabot's weekly digest. A bundled dependency is fixed only by a newer
  version of the driver that bundles it, never by itself.
- **Changing a version** of Appium or a driver: edit it in `tools/appium/package.json` and run, in
  that folder, `npm install --before=<a date a week ago> --ignore-scripts` (its `.npmrc` keeps
  scripts off as well).
  `--before` holds back Appium's own, unbundled dependencies too, and refuses a version younger
  than a week. The lockfile it writes is the change, written by npm rather than by Claude's
  editing tools, so no permission prompt sees it: it goes through review, `security-review`
  included, like any other change. The UI tests are run against it before the pull request, on
  Windows and Android here, and on the Mac when Appium itself, the XCUITest driver or the Mac2
  driver changed. Until the Mac runs Appium from `tools/appium/` (the `ui-tests` skill), the
  maintainer first raises the Mac's global Appium and drivers to the versions in `package.json`
  (`npm i -g appium@<version> --before=<a date a week ago>`, then, for each driver,
  `appium driver install --source=npm appium-xcuitest-driver@<version>` and the like, after
  `appium driver uninstall` of the old one), and what runs there is only as close to the lockfile as those versions make it: Appium's own
  dependencies can differ. How Appium is installed from the lockfile and started is the `ui-tests` skill's.
