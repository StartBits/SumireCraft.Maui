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

Raising a version that `global.json` or `Directory.Packages.props` names is a release, so it waits
for the next release branch -- unless the advisory reaches what the packages ship or the workflow
that publishes them, which makes it a hotfix (the `releasing` skill). That holds for the SDK and
for every package alike.

## Each kind of tool

- **The .NET SDK.** One that Microsoft releases to fix such an advisory can go onto a machine
  without waiting, once the maintainer says so, since `global.json` rolls forward to it; raising
  the version `global.json` names is the release above. The docs site names the same SDK in its own
  `global.json` (step 7 of *A release* in the `releasing` skill).
- **Packages in `Directory.Packages.props`.** Raised as a release, as above; the
  `package-references` rule says how the file is edited. The minimum .NET MAUI version the packages
  ask for is a promise to app authors, not a tool, and is never raised for an advisory.
- **The GitHub Actions.** Dependabot's weekly pull request, read as an outside change (the
  `releasing` and `outside-changes` skills); each new SHA is checked against its action's own
  repository, as *Security* in `CLAUDE.md` says.
- **Tools on the maintainer's machine** -- Appium and its drivers, the JDK, the Android SDK -- are
  not kept current: they are updated when something needs them. Appium comes from npm with many
  dependencies of its own, and a week's wait on Appium does not reach them; `npm install
  --before=<a date a week ago>` holds them back too. The drivers, which Appium installs through npm
  itself, are not held back by that, so they are installed or updated only when the UI tests need
  it. How Appium is installed and started is the `ui-tests` skill's.
