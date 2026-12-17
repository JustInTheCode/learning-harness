---
name: commit
description: Group the uncommitted changes into commits, commit them and push. Use only when the user explicitly asks to commit.
---

The commits hold exactly what was in the working tree when the commit was asked for. Anything noticed while committing is reported, not changed.

This repo is worked on directly on `main`. There are no feature branches and no pull requests.

## 1. Read the change

- `git branch --show-current`.
- `git status --porcelain` and `git diff HEAD`, plus the content of untracked files. In a repo without commits yet, `git diff HEAD` fails. Read the untracked files there.
- If there is nothing to commit, say so and stop.

## 2. Group into commits

One change per commit, usually one commit. Split when the diff contains changes that a reader would not expect under one subject. A subject that needs "and" to be accurate is the tell.

What belongs together in this repo:

- A note, with the `README.md` and `courses.md` lines and the entries in `claude/findings.md` that belong to it.
- A raw note is its own commit and is never combined with its rewrite. The raw version has to stay reachable in history.
- A playground: the solution, the project and its settings file.
- The code in a topic's `claude` folder, with the findings entries it produced.

What is split:

- Two topics.
- A note and unrelated playground work.
- Changes to `CLAUDE.md`, a skill or the shared settings, next to notes.

Grouping is by file where possible and by hunk where a single file holds parts of two changes. Two changes inside one hunk cannot be separated. Say so and commit them together.

## 3. Commit

A commit message is a subject line only, with no body and no trailers. It starts with Add (something new), Modify (existing behaviour or content changes), Fix (a mistake), Remove (a deletion) or Refactor (structure only, no change in content or behaviour). Imperative, capitalised verb, no trailing period. Aim under 72 characters, but never trade precision for length.

Examples: `Add raw note on recursion`, `Modify recursion note into its written form`, `Add playground for recursion`.

For each group, in order:

1. Stage its files by name with `git add -- <files>`, never `git add -A` or `git add .`.
2. For a file split by hunk, write a patch holding only this commit's hunks, taken from `git diff -- <file>`, and stage it with `git apply --cached <patch>`. Write the patch file with the Write tool, outside the repo. Before committing, check that `git diff --cached -- <file>` shows exactly this commit's hunks and nothing else. The remaining hunks stay in the working tree for the next commit.
3. `git commit -m "<subject>"`.

Then show `git log --oneline -n <count>` and push with `git push -u origin <branch>`.
