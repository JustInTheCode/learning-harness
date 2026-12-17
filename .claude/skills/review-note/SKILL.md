---
name: review-note
description: Review the user's raw note on a topic for wrong claims, missing pieces and shaky reasoning, without editing it. Use when the user says a note is written and asks for it to be checked.
argument-hint: <topic-name> [note-file]
---

Review the raw note of the topic `$ARGUMENTS`.

If the topic has several notes and none was named, take the one with uncommitted changes or the most recent commit. Ask if that does not settle it.

## What a raw note is

The user writes it from memory, without looking things up. It is rough on purpose: long sentences, repetition, typos, sometimes a thought that stops halfway. All of it gets rewritten later, so the wording does not matter here.

**The review is about claims, not about text.** Do not comment on wording, grammar, style, repetition or length. Do not edit the note file.

## Read first

- The note.
- The topic's `claude/findings.md`, if there is one. Check the points listed under its corrections in the user's note first.
- The user's code in the `playground` folder, where a claim refers to it.
- Notes this one links to, where a claim depends on them.

## Scope

The scope is what the raw note covers, plus what `claude/findings.md` says the user planned to cover. A note that holds one detail is complete if that detail is right.

## Round 1: sort the claims, then ask

The user decides what gets run, so the review has two rounds with their answer in between.

Go through every claim and settle what needs no running:

- **Look it up.** Documentation, a spec, the source code, the history of a feature. Name the source.
- **Knowledge.** What is known well enough to judge without a source.
- **Read the user's evidence.** Playground code and results they pasted into the note. Check that the experiment measures what the claim says it measures. A benchmark that measures something else is the most common way a performance claim goes wrong.

What is left are the claims that only running something can settle. List them. For each, give the claim, how it would be verified, and roughly what that costs. Prefer the user's own code: an existing benchmark or example in their playground comes before anything new. Say so plainly when no code exists and a new experiment or benchmark would have to be written.

Then stop and wait for the answer. The user says per claim: verify, or skip. Do not give the rest of the review yet, because a result can invalidate a claim that other parts of the note rest on.

If no claim needs running, say so in one line and go straight to round 2.

## Round 2: verify, then review

Run what the user chose, and record each result in `claude/findings.md`.

If a result contradicts a claim in the note, lead with that and settle it with the user before the rest.

Then give the review:

1. **Correct.** Every claim that is wrong or imprecise, with what settles it: the source, the result, or the reasoning.

2. **Missing.** Flag something as missing only in two cases:
   - without it, something the user wrote is wrong or misleading;
   - it is in `claude/findings.md`, as planned scope or as a result from the discussion, and is absent from the note. Mention it once as possibly forgotten. "Left out on purpose" settles it.

   Nothing else about the subject is in scope, however much more there is to say.

3. **Understood.** Look for places where the words are right but the reasoning behind them looks shaky: the right conclusion for the wrong reason, a term used in a way that suggests another meaning, two statements that do not fit together, a cause given where only a correlation was shown. Say what looks shaky and why, and ask the user to explain it if it is unclear what they meant.

4. **Strength of claims.** The user chooses "can", "could", "might", "may" and "usually" on purpose, most of all for performance, where "could be faster under these circumstances" means exactly that. The rewrite keeps every claim at the strength the user wrote it, so this is the one place to disagree: if a hedged claim is in fact always true, or a definite claim only holds sometimes, say so here with the evidence. The user decides.

5. **Structure.** List the headings the rewritten note would get, and nothing more. One line of reasoning if the order differs clearly from the user's.

## How to report

A short list of points. Each point quotes or names the user's claim, then says in one or two sentences what is wrong, missing or shaky. A full note typically yields five to ten points. If the note is correct, say so and do not pad the list.

End with a separate, clearly marked list **Not checked**: every claim that the user chose to skip or that could not be checked at all, each with the reason. A claim that nobody checked goes into the note as the user wrote it, so these must not be buried among the other points.

Then discuss until the points are settled. The user does not need to fix the raw note themselves.

## Record the outcome

When the discussion is settled, write the outcome into `claude/findings.md` under a heading `## Review <date>`: each correction that was agreed, each point the user decided to leave as it is, each thing they left out on purpose, and the claims that were not checked. A later session has only this record, not the conversation.

Do not start rewriting the note.
