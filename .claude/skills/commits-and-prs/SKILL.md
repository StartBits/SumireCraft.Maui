---
name: commits-and-prs
description: Making a commit or opening a pull request for SumireCraft.Maui -- what to check just before committing, how long a message is, what goes in and what stays out, and how a message reaches git and gh safely. Use whenever a commit is made or a pull request is opened. Where they sit in the work -- branches, review, who merges -- is *Git workflow* and *Review* in CLAUDE.md.
---

# Commits and pull requests

Short enough to read at a glance: the history is read by people skimming it, and what took a
conversation to decide is in the change and its review, not repeated in the message.

## Before a commit

- **C# touched: fetch its diagnostics.** When Claude Code runs inside VS Code, call
  `getDiagnostics` with each touched C# file's `uri`, hints included, and fix what it shows. An
  edit's diagnostics usually arrive by themselves, but not always: a file created with Write once
  brought none, and its hints were seen only after the commit. Outside VS Code there is no
  `getDiagnostics`; the `code-analysis` skill says what to do instead.
- The commit check (`.claude/hooks/check-commit.mjs`) runs as the commit is made; a commit it stops
  is fixed, not forced through.

## A commit

- **The subject is one line, in English, in the imperative**: `Link the README to the
  documentation site`, not `Linked ...` or `This links ...`. It says what the change does for the
  repository, not which files it touched.
- **A body only when the subject cannot say why**, and then a line or two. No lists of files, no
  account of how it was tested.
- **It ends with the attribution line** the session gives for commits (a `Co-Authored-By:` line), on
  every commit, after a blank line.

## A pull request

- **The title** is the commit's subject when there is one commit, or the same kind of line for the
  whole when there are several.
- **The description is about three lines**: what changed and why, for someone who has not seen the
  conversation. It ends with the attribution line the session gives for pull requests.
- **What stays out**: the number of tests that passed and what was built (CI shows its own), and
  how the change was arrived at. Which platforms were not run is said to the maintainer in the
  conversation, as *Commands* in `CLAUDE.md` asks. Say in the description only what the maintainer
  must do before merging, when there is something.

## Passing a message

A message is written to a file in the scratchpad with Write, and handed over as a file: the commit
message with `git commit -F <file>`, the description with `gh pr create --body-file <file>`. Text on
a command line passes through the shell's quoting, and it is matched against the permission rules
in `.claude/settings.json` as part of the command: a description that mentioned `gh pr checkout`
once stopped its own `gh pr create`, which a deny rule took for a checkout. A title has no file of
its own; if a rule stops one for words in it, the title is worded differently. That is the only
case: what a rule stops in a command, as opposed to the words of a message, is not worked around.

Whatever the maintainer asks to change in a message is changed on the branch, before the merge.
