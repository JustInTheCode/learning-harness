---
name: write-note
description: Rewrite the user's reviewed raw note into the finished note. Use only when the user explicitly asks for the rewrite.
argument-hint: <topic-name> [note-file]
---

Rewrite the note of the topic `$ARGUMENTS`.

If the topic has several notes and none was named, ask which one.

## 1. Guards

**The raw note must be committed.** Run `git status --porcelain -- <note file>`. If the note is untracked or has uncommitted changes, stop and ask the user to commit it first. Git history is the only place the raw version survives.

**There should be a review.** Read the topic's `claude/findings.md`. If it has no `## Review` section newer than the raw text, say so and ask whether to continue without one.

## 2. Inputs

- The raw note as committed.
- `claude/findings.md`: the agreed corrections, the points the user chose to leave, the verified results.
- The user's `playground` and the code in the `claude` folder, for what the code actually does.

## 3. Rewrite

Rewrite the whole note, following the `note-style` skill. The result will look nothing like the raw text, and that is expected. Choose the structure freely.

Three rules protect what the user wrote, so that they can read the result as a fresh text without comparing it to the raw version.

**No claim is lost.** Every claim in the raw note is in the final note, apart from repetition of the same claim and what the review record says to change or drop. A claim that the review corrected is replaced by its corrected form.

**No claim changes strength.** "Can", "could", "might", "may", "usually" and "in most cases" stay exactly as the user wrote them, and a claim they stated as definite stays definite. Conditions stay attached to their claim: "faster under some condition" is never shortened to "faster". The user chooses these words on purpose, most of all for performance. If a claim's strength looks wrong, leave it and mention it in the report.

**Add no claims of your own.** Additions are limited to what the review agreed on and to the connecting explanation a reader needs. Whether something is missing, and whether a claim was checked, was settled in the review and is not reopened here. Do not put markers such as "(not verified)" into the text.

## 4. Extending an existing note

When the note already has a written version and the user has added raw material to it, work the new material into the existing sections. Do not append it as a block of its own, and do not rewrite the parts that were already finished beyond what the new material requires. `git log -p -- <note file>` shows what was added since the last rewrite. If the new material contradicts what the note said, do not resolve it silently. Report it.

## 5. Self-check

Before finishing, go through the raw note claim by claim and confirm that each one is in the final note at the same strength. Fix what is missing.

## 6. Update the index

In `README.md`, set the topic's one-line description to match the note.

## 7. Report

Report only exceptions, in a few lines:

- "Nothing dropped", or each thing left out and why.
- Any claim whose strength looks wrong, and any contradiction found while extending.

Do not list wording or structure changes.
