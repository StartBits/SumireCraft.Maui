---
name: repository-setup
description: Who holds the repository and the packages (the StartBits organizations on GitHub and nuget.org), how a maintainer is added or leaves, and what is set up on GitHub -- the organization's settings, rulesets, the release environment, the Actions policy, security features, code scanning, Dependabot, the weekly audit. Use when a maintainer joins or leaves, when one of those settings is checked, changed or gets in the way, or when the nuget.org Trusted Publishing policy is touched, as a release that adds a package must. The steps of a release are the releasing skill.
---

# Accounts and what is set up on GitHub

The rules these settings back -- branch names, merge commits, what merging into `main` means -- are
*Git workflow* in `CLAUDE.md`, and the steps of a release are the `releasing` skill.

## Accounts

The repository belongs to the StartBits organization on GitHub, and the packages to the StartBits
organization on nuget.org. StartBits is the company the library is published under; the
organizations are its, so that no one person's account holds either.

A maintainer is a person with an account of their own on each site, made a member of both
organizations:

- **GitHub.** Write or Maintain on this repository, never Admin or organization owner, which could
  change the rulesets and the `release` environment. Write at least, because a code owner without
  it is ignored. In `.github/CODEOWNERS`, their name goes beside the maintainer's on the first
  line, `*`, never on a line of its own at the end: a later line wins, and `* @them` there would
  make them the only owner of everything, `.claude/` and `.github/` included. On the lines below
  it, which name the paths *Security* in `CLAUDE.md` lists, their name goes only once it has been
  decided to trust them with those paths: any one owner of a line can approve a change to it.
- **nuget.org.** Collaborator, unless there is a reason for administrator, which can change the
  organization's Trusted Publishing policy. No personal API key: packages are published by
  `release.yml` alone.

Then look again at three things in *What is set up on GitHub*: the review ruleset's bypass,
which goes once there is a second code owner, the creation ruleset's bypass, which stays, so that
release branches are still cut by the organization's owner and not by the new maintainer, and the
`release` environment's required reviewers, where *Prevent self-review* goes on once there is a
second one.

Trusted Publishing ties the nuget.org organization's policy to the member who created it, and
`NUGET_USER` names that member's nuget.org user name. If they leave the organization the policy
stops working, so a remaining administrator makes it again, with everything the comment at the top
of `release.yml` asks for -- the `release` environment above all -- and `NUGET_USER` changes with
it.

The policy lets the workflow push only new versions of the packages it names, so a release that
adds a package cannot publish it as it stands. Before that release's pull request into `main` is
merged, an administrator switches the policy's scope to *Push new packages and package versions*
and adds the new one's name; once it is published, the scope goes back to *Push only new package
versions*. Look at the list of names each time the policy is saved: in 1.1, adding
`SumireCraft.Core` dropped the names already there once, and they had to be picked again.

Anyone else contributes by a pull request from a fork, which the rulesets hold for a code owner.

## What is set up on GitHub

The StartBits organization's own settings: two-factor authentication required of every member,
members' base permission at **No permission** so that each repository grants its own, and only
owners creating repositories. If they are not in place, walk the maintainer through them first. The
maintainer is its one owner; their two-factor recovery codes are what stand between a lost phone
and a lost organization, so check they are kept somewhere safe.

The repository is guarded on GitHub's side too, which nothing in Claude Code can do for commits
made elsewhere (*Security* in `CLAUDE.md`). If one of these is missing, walk the maintainer through
it:

- **Rulesets.** On `main` and `release/**`, two of them. The first, with no one on its bypass
  list: changes only by pull request, the CI check passing, no force-push, no deletion. Its
  check is not required when a branch is created (*Do not require status checks on creation*),
  or no release branch could be pushed (step 1 of *A release* in the `releasing` skill). The
  second: a code owner's review (`.github/CODEOWNERS`), which a push after the approval dismisses.
  On `release/**` alone, a third: *Restrict creations*, with **Organization admin** on its bypass
  list in **always** mode, since a branch is created by a push and not by a pull request. A release
  branch can be deleted by no one (step 5 of *A release* in the `releasing` skill), so only the
  organization's owner cuts one. On tags `v*`, a fourth: no update and no deletion, so a
  published version's tag always points where it did.

  The review is a ruleset of its own because of its bypass. GitHub never counts the author's
  own approval, and Claude opens pull requests from the maintainer's account, so while the
  maintainer is the only code owner the second ruleset needs a bypass, in **pull requests
  only** mode. A bypass lifts every rule of its ruleset; kept apart, it lifts the review and
  leaves CI and the ban on direct pushes standing. The repository belongs to the StartBits
  organization, where a bypass names a role rather than a person: **Organization admin**, held
  by the maintainer alone. Anyone given that role later can skip the review and cut a release
  branch too, so look at both bypasses again whenever an owner is added. Take the review's
  away when a second code owner joins; the creation ruleset's stays.

  Creating a `v*` tag is not restricted, though a tag made by mistake can then be neither moved
  nor deleted. `release.yml` makes the tag with `GITHUB_TOKEN`, and GitHub refuses GitHub Actions
  on a ruleset's bypass list (*must be part of the ruleset source or owner organization*), so a
  restriction would stop the release itself. A GitHub App of the organization's own could make
  the tag instead, at the cost of a private key and one more action; it was put to the
  maintainer, who chose not to have it. What keeps a tag from being made by hand is care:
  Claude Code asks before `git push`, `gh api` and `gh release`, step 6 of *A release* in the
  `releasing` skill passes `--verify-tag`, and a release made in the browser picks the existing
  tag rather than typing a new one. `check-versions.ps1` takes every version tag (`v1.2.3`) as published, so a stray one
  with the next number stops that release before it publishes, and one with a higher number
  (`v9.0.0`) stops every release below it. Whoever finds one tells the maintainer before anything
  else: removing it means lifting the tag ruleset, and that is theirs to decide.
- **Merge commits only.** The rulesets on `main` and `release/**` allow no other merge method
  (*Git workflow* in `CLAUDE.md`), and the repository's settings (*General*, *Pull Requests*)
  allow merge commits alone too, so the merge button offers nothing the rulesets would refuse.
- **The `release` environment**, which `release.yml`'s publish job runs in: the maintainer as
  required reviewer, deployments from `main` only, and `NUGET_USER` as its secret rather than the
  repository's. It holds only if the nuget.org policy names the environment too (the comment at
  the top of `release.yml`). Leave *Prevent self-review* off: the merge that starts the run is
  the maintainer's, and while they are its only reviewer, no one else could approve it.
- **CODEOWNERS.** Once pushed, open `.github/CODEOWNERS` on GitHub: a line it cannot use is
  marked there.
- **Actions**, in the organization's settings so that every repository there inherits them:
  only actions by GitHub and those named one by one under *Allow or block specified actions and
  reusable workflows*, `NuGet/login` alone for now; full-SHA pinning required; approval before
  any outside contributor's pull request runs a workflow, every time and not only the first.
  Marketplace verified creators are not allowed as such: an action from anyone else is named
  there by the organization's owner before a workflow uses it.
- **Security.** Secret scanning with push protection, the dependency graph, Dependabot alerts,
  and private vulnerability reporting. Dependabot *security updates* stay off, though GitHub
  suggests them: their pull requests rewrite `tools/appium/package-lock.json` without the week's
  wait the `keeping-current` skill keeps, and one that raised a NuGet package, should GitHub come
  to read those versions, would be a release. The alerts alone are wanted, and that lockfile is what
  they cover (*Dependabot alerts* below).
- **Code scanning.** CodeQL's default setup, for C# and the workflows, on pushes and pull
  requests to `main` and once a week. It leaves the release branches out: in 1.2 neither the push
  that made `release/1.2`, nor a pull request into it, nor that pull request's merge was scanned
  (2026-12-04), perhaps because they are guarded by rulesets rather than by branch protection, a
  guess not checked against GitHub's documentation. So a release branch's changes are first
  scanned by the release's pull request into `main`, as #104 was for 1.2.0 (2026-12-26); its
  results do not hold up a merge, as no ruleset requires them. It needs no workflow file, and
  GitHub keeps its version.

  C# is read without a build (`build-mode: none` in its log): nothing is compiled, but CodeQL runs
  `dotnet restore` on the solution and each project to find what they reference (seen in #104's
  log), so what a pull request's build files say can run there too, on GitHub's runner. In #104
  every one of those restores failed (2026-12-26), it seems because the runner lacked the workload
  set `global.json` names, and the scan went on without them.

  Its status page carries a standing warning, *Low C# analysis quality*: it knew the target of 70%
  of calls and the type of 77% of expressions in 1.2.0, and asks for 85% of each. The restores are
  not the main cause: 1.1.0, where they worked, had 72% and 78%. So no alerts means none in what
  it could follow, not that there is nothing to find; the tests and the review remain what a change
  is judged by. The page suggests a scan that builds. That has not been tried: it would be a
  workflow of our own to keep, with the workloads for whatever it is to build, for a second look at
  what CI already builds and tests.

  It leaves JavaScript out: the only JavaScript is the hooks under `.claude/`, and with it chosen
  the analysis failed, having found JavaScript and extracted none (2026-11-28). The hooks are read
  by `security-review` instead. A language taken out leaves its last result behind: that failure
  still showed as *Code scanning configuration error* a month later, until the maintainer deleted
  its configuration on the status page (2026-12-26).
- **Dependabot version updates** for `github-actions` alone, in `.github/dependabot.yml`: the
  workflows sit outside the package paths, so its pull requests can go to `main`. Not for NuGet:
  the .NET MAUI version is a minimum chosen on purpose, and raising it is a release (*Packages* in
  `CLAUDE.md`). An advisory against a NuGet package is heard of from the weekly audit, not from
  Dependabot's alerts.
- **The weekly audit** (`audit.yml`), of the NuGet packages and of Appium's lockfile, mails its
  failures to whoever last changed its `cron` line, or, once GitHub has turned the schedule off
  for inactivity, to whoever turned it back on; and only if that person's notification settings
  send failed Actions runs. When a maintainer joins or leaves, look at who that is, and at their
  settings.
- **Dependabot alerts** can be counted on for `tools/appium/package-lock.json` alone, so none open
  says nothing about the rest. For NuGet the dependency graph they rest on reads the project files
  and no `Directory.Packages.props`, where the versions are: it lists every package as `>= 0`,
  the root's and the tests' alike, and no transitive one (seen 2026-12-26, before the sample had a
  file of its own). For an action they need a version tag, and the workflows name a commit SHA
  (GitHub Docs, read 2026-12-26), so nothing can be counted on to tell of an advisory against an
  action. GitHub's *automatic dependency submission*, which would give the graph the NuGet versions,
  is not used: the weekly audit already checks those packages for advisories. Turning it on would
  likely do nothing by itself, since it runs only for `nuget` in `dependabot.yml` or a project or
  `.sln` at the root, and GitHub Docs do not list `.slnx`.

  They reach a maintainer by mail only if they watch the repository with
  *Security alerts* ticked (Watch, Custom) and have *Dependabot alerts: New vulnerabilities* set
  to email in their own notification settings; even then only a new critical or high one is
  mailed. *Dependabot alerts: Email digest*, weekly, mails the rest (GitHub Docs, read
  2026-12-06). A maintainer who joins sets all three.
