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
SDK and for every package there alike. The packages only the tests or only the sample use are
versioned in `tests/Directory.Packages.props` and `samples/Directory.Packages.props`, which are not
package paths: raising one goes to `main` like any change outside the packages.

## Each kind of tool

- **The .NET SDK.** One that Microsoft releases to fix such an advisory can go onto a machine
  without waiting, once the maintainer says so, since `global.json` rolls forward to it; raising
  the version `global.json` names is the release above. The docs site names the same SDK in its own
  `global.json` (step 7 of *A release* in the `releasing` skill).
  `global.json` rolls forward to the latest patch only (`latestPatch`), within one feature band
  such as 10.0.4xx, because a workload set belongs to a band: `latestFeature` would have
  `actions/setup-dotnet` install 10.0.500 the day it appears. Moving to a new band is a release
  that raises the workload set with it.
- **Following Visual Studio.** The maintainer keeps Visual Studio at its latest, and `global.json`,
  not Visual Studio, chooses the SDK: Visual Studio's own MSBuild builds with the SDK and workload
  set `global.json` names when they are installed (seen with Visual Studio 18.12.1 building
  all four platforms on an SDK it had not installed). The maintainer updates Visual Studio and
  installs and uninstalls SDKs, by hand, with Microsoft's installer from the .NET download page;
  Claude names the version and where to get it, runs no install script, and neither installs nor
  uninstalls one, nor raises its own rights to. When Visual Studio is updated:
  1. The SDK `global.json` names is installed on its own first, because the update may take its
     band away (Visual Studio 18.12.0 took a whole major version away). A patch within the same
     band needs none of this: `latestPatch` rolls forward to it.
  2. Visual Studio is updated.
  3. While a newer SDK is out and `global.json` still names the one before it, that is all: the
     repository does not follow Visual Studio. Moving onto the latest SDK is a decision of its own,
     the maintainer's, made with the judgement of step 4.
  4. Once `global.json` names the latest SDK, judge whether Visual Studio's SDK and workload set
     will do. They will when they have waited their week; when every iOS and Mac Catalyst pack
     they choose finds the Xcode it asks for on the macOS runners the UI tests use -- the latest
     .NET's and the previous one's, an application's and a library's, each with its own Xcode if
     need be (GitHub's runner-images repository lists each image's); and when the packed packages'
     `lib/` folders match the last release's (*The .NET MAUI workloads* below).
  5. If they will, pin `global.json` to them, which is a release. The SDK from step 1 is
     uninstalled once neither `main` nor the docs site's `global.json` (step 7 of *A release* in the
     `releasing` skill) names it. If they will not, keep the pin, and judge again when Visual
     Studio brings another SDK or workload set, or a runner image brings another Xcode.

  Which iOS and Mac Catalyst packs a band carries for the .NET before its own is written down
  nowhere as a policy; it is only what has been seen, so read it again before relying on it. In
  workload set 11.0.100.1, of the latest SDK's band (11.0.1xx), the iOS manifest 27.2.11039 listed
  for .NET 10 only the pack .NET 10 first shipped with (`net10.0_26.0`, asking for Xcode 26.0),
  while set 10.0.404, of .NET 10's own band (10.0.4xx), carried newer ones in its iOS manifest
  27.2.10000 (up to `net10.0_27.2`). Android's manifest 37.2.31 in set 11.0.100.1 carried the same
  .NET 10 pack as set 10.0.404 (`Microsoft.Android.Sdk.net10` 36.1.118). Seen by reading each
  set's `sdk-manifests/<band>/workloadsets/<set>/microsoft.net.workloads.workloadset.json` under
  the SDK's folder, which names each manifest's version and the folder it is in
  (`"Microsoft.NET.Sdk.iOS": "27.2.10000/10.0.100"` is in `sdk-manifests/10.0.100`, not `10.0.400`),
  and then that manifest's `microsoft.net.sdk.ios/<version>/WorkloadManifest.json` (and
  `microsoft.net.sdk.maccatalyst`, `microsoft.net.sdk.android`), for the packs it lists for the
  previous .NET. An application takes the newest of them and a library the first, and the Xcode a
  pack asks for is `_RecommendedXcodeVersion` in its `targets/Microsoft.iOS.Sdk.Versions.props`
  (`Microsoft.MacCatalyst.Sdk.Versions.props` for Mac Catalyst), or the property that value names.
- **The .NET MAUI workloads.** `global.json` pins a workload set (`workloadVersion`), so CI and
  every machine build against the same Android, iOS, Mac Catalyst and Windows packs, whatever
  Visual Studio last installed. A machine without that set stops every build in this repository
  with `MSB4242` until it is installed. The maintainer installs it by hand, as an administrator;
  Claude names the command, and neither runs it nor raises its own rights to run it. It is run
  from inside the repository, so that `global.json` is read:
  `dotnet workload install maui-windows android ios maccatalyst` in an administrator's PowerShell,
  or `sudo TMPDIR=/tmp dotnet workload install maui` on the Mac. `dotnet workload search version`
  lists the sets for the SDK band, and nuget.org dates them
  (`Microsoft.NET.Workloads.<band>`, where set `10.0.404` is package version `10.404.0` and
  `10.0.405.1` is `10.405.1`). A
  set follows the week's wait and is raised as a release, like the SDK. Before raising one, pack
  and compare the packages' `lib/` folders with the last release's: a newer platform version
  there (`net10.0-android36.0` becoming `36.1`) is refused by an application whose SDK is older.
- **The Windows SDK projection.** `src/Directory.Build.props` holds the libraries' Windows target
  at `WindowsSdkPackageVersion` 10.0.19041.57, what the .NET 10 SDK uses, so that the package asks
  an application for no newer WinRT.Runtime than its SDK brings. It is an MSBuild property, not a
  `PackageVersion`, so neither Dependabot nor `audit.yml` sees it. It holds for `net10.0` alone,
  is not raised with the SDK, and goes when the packages stop targeting `net10.0`.
- **Packages in `Directory.Packages.props`.** Those in the root's are raised as a release, and those
  in `tests/`'s and `samples/`'s without one, as above; the `package-references` rule says how the
  files are edited. `Syncfusion.Maui.Toolkit`, the sample's, is raised only along with .NET MAUI, as
  `samples/Directory.Packages.props` explains; should an advisory reach it before then, the sample's
  popup is taken out or made with something else, whichever the maintainer says. The minimum .NET
  MAUI version the packages ask for is a promise to app authors, not a tool, and is never raised for
  an advisory. `audit.yml` is what hears of an advisory against a package in any of the three, once
  a week: GitHub's dependency graph reads none of them, so Dependabot's alerts cannot be counted on
  for them (*Dependabot alerts* in the `repository-setup` skill).
- **The GitHub Actions.** Dependabot's weekly pull request, read as an outside change (the
  `releasing` and `outside-changes` skills); each new SHA is checked against its action's own
  repository, as *Security* in `CLAUDE.md` says. It brings a newer version, a week old, and does not
  say that one in use has an advisory; nothing here can be counted on to, as Dependabot's alerts
  skip an action named by its SHA and `audit.yml` does not look at actions.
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
  driver changed; `ui-tests.yml` then runs all four on the pull request, which touches
  `tools/appium/`. How Appium is installed from the lockfile and started is the `ui-tests` skill's.
