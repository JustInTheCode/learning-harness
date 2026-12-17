---
name: complete
description: Tick a course chapter in courses.md and remove a note file that was left empty on purpose. Use when the user says a chapter or topic is done.
argument-hint: <topic-name or chapter title>
---

Complete `$ARGUMENTS`.

## 1. Find what is meant

The argument is a topic folder name or a chapter title from `courses.md`. If nothing was given, use the topic this session has been about, and ask if that is unclear.

- **A topic:** find the chapter lines in `courses.md` that link to it and are not ticked yet. If there are several, ask which ones are completed.
- **A chapter title:** find that line. If it links to a topic, continue with that topic. If it has no link, skip to step 3.

A topic that no chapter links to is fine. Do step 2 and skip step 3.

## 2. Look at the note

Open the topic's note file.

- **Only the title line.** Ask whether the user meant to write no note. If yes, delete the empty note file. The `playground` folder and the `claude` folder stay, because verified results can be worth keeping without a note, unless the user says to remove them. If the topic folder is empty after that, remove it, its line in the README index and its link in `courses.md`. If one of the two folders remains, point the README line and the course link to the topic folder. If no, the user still plans to write: stop here and leave the chapter unticked.
- **Raw text that has not been rewritten.** A raw note has no `## Key points` section under the title. Point that out and ask whether to complete anyway.
- **A written note.** Leave it alone.

For a topic with several notes, check each one.

## 3. Tick the chapter

Change `- [ ]` to `- [x]` on the chapter lines settled in step 1. Do not change anything else on those lines.

## 4. Report

Say in one or two lines what was ticked and what was removed, and whether `git status --porcelain` shows uncommitted changes.
