---
name: code-analysis
description: Keeping src, tests and samples free of warnings and of the suggestions an editor shows (IDE and CA hints), and the full sweep that a new .NET SDK calls for. Use when the SessionStart hook says the SDK changed, when the maintainer asks for a sweep, when C# was edited with Claude Code outside VS Code, when a diagnostic or an .editorconfig rule needs deciding, or when Visual Studio is involved -- an error only it shows, or "it builds in Visual Studio" taken as proof.
---

# Code analysis

The build stays at 0 warnings, and the editor shows no suggestions either: in `src/`, `tests/` and
`samples/` alike, save the sample's warnings that something of SumireCraft's own is obsolete
(*Commands* in `CLAUDE.md`). Two things keep it there.

- **Each edit.** After every Write or Edit of a C# file, the VS Code extension hands Claude what
  VS Code now reports for that file, inside `<ide_diagnostics>`, hints included. Fix them before
  moving on. The commit check (`.claude/hooks/check-commit.mjs`) rebuilds the projects the change
  touched and blocks one that prints a warning.

  They do not always arrive, so they are fetched once more before each commit (the
  `commits-and-prs` skill).

  Only warnings reach a build; a hint never does. So the hints of an edit are seen only when Claude
  Code runs inside VS Code. Working from a terminal, nothing reports them: tell the maintainer, and
  before the work is called done, open VS Code and run the sweep below over what changed (steps 1
  to 4; step 2 can be narrowed to the changed files by passing their `uri`), or sweep with
  `dotnet format` as *When VS Code shows nothing* says.
- **A new SDK.** A file nobody edits stays as clean as it was, until a new SDK brings analyzers
  that see it differently. The SessionStart hook (`.claude/hooks/analysis-sdk.mjs`) compares
  `dotnet --version` with the SDK of the last sweep, and says so when they differ. Visual Studio
  updates bring new SDKs, so expect it after one.

## The full sweep

1. **Make sure VS Code is analysing.** `.vscode/settings.json` sets
   `dotnet.backgroundAnalysis.analyzerDiagnosticsScope` to `fullSolution`, which is meant to have
   every file analysed, not only the open ones; it has not always done so (*When VS Code shows
   nothing*). Call `getDiagnostics` on a file known to have a diagnostic, or on any file
   in `src/`. If nothing at all comes back, or a file not open in the editor reports nothing it
   should, see *When VS Code shows nothing* below.
2. **Read every diagnostic.** Call `getDiagnostics` without a `uri`. The result is too large to read
   in place and is saved to a file; summarize it:

   ```powershell
   node .claude/skills/code-analysis/summarize-diagnostics.mjs <the saved file>
   ```

3. **Fix them**, in all three folders. Before removing a `using` or simplifying a name in a file
   under `Platforms/` or with a platform suffix, remember VS Code analyses one target framework per
   project; the full build in step 4 is what proves the other platforms still compile.
4. **Build every target framework** at 0 warnings, save the sample's `CS0618` for SumireCraft's own
   obsolete types (what `ownObsolete` in `check-commit.mjs` lets through): count the rest, and it
   is 0. Then run the unit tests:

   ```powershell
   dotnet build SumireCraft.Maui.slnx -c Release
   dotnet test --project tests/SumireCraft.Maui.UnitTests/SumireCraft.Maui.UnitTests.csproj -c Release
   ```

5. **Record the SDK** as swept, so the hook stops asking:

   ```powershell
   node .claude/hooks/analysis-sdk.mjs --record
   ```

The fixes are a meaningful change when they alter code, so they go to `maintainer-review` like any
other.

## When a suggestion cannot be followed

VS Code's C# extension carries a compiler newer than the SDK's, and can suggest syntax the build
rejects. Try the suggestion and build; if the SDK refuses it, find out why the editor thinks
otherwise rather than silencing the rule. `IDE0028` once suggested `[with(capacity)]`, a preview
feature, because `LangVersion` was `latest`; `Directory.Build.props` now leaves the language version
to the target framework.

A rule that the project disagrees with is decided by the maintainer, and goes in `.editorconfig`
with a comment saying why, the way the test-only exemptions (`IDE0017`, `IDE0022`, `CA1859`) are.

## When VS Code shows nothing

- **The .NET runtime was updated while VS Code was open.** The C# language server keeps running on
  the old one and fails on every request (`Could not load file or assembly 'System.Runtime.Numerics'`
  in the C# output log, under `%APPDATA%\Code\logs\<session>\window1\exthost\ms-dotnettools.csharp\`).
  Ask the maintainer to run *Developer: Reload Window*.
- **A change to `Directory.Build.props` or a project file** is not always picked up. Reload Window
  again.
- **A hint is not in the Problems panel.** Suggestions arrive in VS Code as hints, which the editor
  draws as faint dots and the Problems panel leaves out. `getDiagnostics` returns them.
- **Files that were not open went unanalysed, `fullSolution` notwithstanding**, on 2026-12-12 and
  again on 2026-12-16 (C# extension 11.10.7, SDKs 10.0.404 and 10.0.405): `getDiagnostics` without
  a `uri` returned nothing after Reload Window and a restart, and a rule broken on purpose in a
  closed file was not reported in three minutes, while the same in an open file was. A newer
  extension may behave otherwise; try steps 1 and 2 first. When one Reload Window has not brought
  the diagnostics back, do not ask for another: sweep with the SDK, which needs no editor, in place
  of steps 1 and 2.

  ```powershell
  dotnet format style SumireCraft.Maui.slnx --verify-no-changes --severity info --no-restore
  dotnet format analyzers SumireCraft.Maui.slnx --verify-no-changes --severity info --no-restore
  dotnet format style SumireCraft.Maui.slnx --verify-no-changes --severity hidden --diagnostics IDE0005 --no-restore
  ```

  The third line is for `IDE0005`, an unnecessary `using`, which is hidden by default and does not
  show at `--severity info`; asked for alone, it reported one put there on purpose and nothing
  else (2026-12-16, SDK 10.0.405, under a minute). `--include` with the changed files' paths
  narrows any of them to what changed.

  First prove that the first two see: break a few rules on purpose in files nobody has open -- a
  braceless `if` (`IDE0011`, a warning here), an explicit type where `var` is preferred (`IDE0007`,
  a suggestion), an `internal` method that could be `static` (`CA1822`) -- and see each one
  reported. Put them back and see `git status` clean: a suggestion left behind does not stop a
  commit. Then go on from step 3.

## Visual Studio

- **An error that only Visual Studio shows** is usually stale state from an earlier failed restore.
  Reproduce it with `dotnet build` (and Visual Studio's own `MSBuild.exe`) before changing
  anything; if neither shows it, restore NuGet packages in Visual Studio or delete `.vs`. Not every
  Visual Studio-only diagnostic is stale, though: Visual Studio runs some analyzers at settings the
  CLI build does not (CsWinRT's, for one, of which `.globalconfig` turns off CsWinRT1028 and
  CsWinRT1030, as *Conventions* in `CLAUDE.md` says).
- **A Visual Studio build covers only the target framework selected in the toolbar.** "It builds in
  Visual Studio" says nothing about the other three; build from the command line to know.

## Raising the severity of whole categories

Tried and set aside on 2026-10-31: `dotnet_analyzer_diagnostic.category-Style.severity = warning`
makes the build report the style rules, but it also wakes the rules that are silent by default --
`IDE0058` (an unused return value) alone gave about 150 warnings, most in the tests -- and a
category setting overrides the `:severity` written on an option, so a category set to `none` also
turns off `csharp_prefer_braces = true:warning` and its kind. The editor's suggestions, kept at zero
as above, are the list to follow instead.
