---
name: harness
description: How to write and edit the files that steer the work in this repo, which are CLAUDE.md and the skills. Use before creating or changing any of them.
user-invocable: false
---

# Writing harness files

The harness is `CLAUDE.md` and the skills in `.claude/skills`. The journal's entries, the findings files and the notes are records, not harness.

## Where a rule goes

Every rule and every fact has one owner. Another file that needs it uses it and does not restate it.

- **A habit or a standing fact goes into `CLAUDE.md`.** Something that applies throughout a discussion has no point at which a skill could be loaded, so it has to be in view all the time. For example the two logs, the folder layout, and how to answer.
- **A moment goes into a skill.** Something that starts at a recognisable point and ends with a result. For example reviewing a note, creating a playground, or editing a harness file, which is why this text is a skill.
- To decide, ask whether there is a clear point at which it starts. If there is, it is a skill. If it has to be remembered throughout, it goes into `CLAUDE.md`.
- The order in which the skills are used is a standing fact and lives in `CLAUDE.md`.
- **Content goes into a file of its own.** Content is what gets written by following a rule, for example the journal's entries, a topic's findings, the course list or the agreed terms. The rule that governs it stays with its owner.
- A content file is imported into `CLAUDE.md` only when every session needs what is in it, for example the agreed terms. For any other content file, `CLAUDE.md` or a skill says at which moment to read it.

## What a skill says

- What to do, what to report, and where to stop.
- Nothing about what ran before it or what runs after it. A skill that calls another may name it.
- Nothing that `CLAUDE.md` already says. That file is always loaded.

## The description

- First what the skill does, then when to use it.
- A skill that must only run on request says "Use only when the user explicitly asks". Do not block it with `disable-model-invocation`, which also blocks it when the user asks in plain words.
- A skill that only Claude uses gets `user-invocable: false`, which keeps it out of the user's menu.

## Wording

- "The user", never a name.
- A reason is one clause, and only on a rule that needs judgment in cases the rule does not list. A mechanical step gets none.
- No history, no dates, no anecdotes. Where a rule comes from goes into `journal.md` as a `decision` line.
- Use the words the repo already uses.
- Use an example only where the rule cannot be understood without one, for instance to show a format. Mark it as an example.
- An example names nothing that can change: no agreed term, no subject from a course, no file or folder that may be renamed. Use a placeholder or a general description.

## Before finishing

- Read every sentence that was added or changed and ask which file owns it. Search the other files for the same rule and remove the copy.
- A rename touches every file that uses the old word. Search for it.
- When a command or a path in a skill changed, run the steps once with a throwaway topic and remove it again.
- Check that every changed skill header is valid. A colon followed by a space inside a description breaks it.
