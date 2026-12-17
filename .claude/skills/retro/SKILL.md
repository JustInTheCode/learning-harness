---
name: retro
description: Read journal.md, find what keeps going wrong, and propose at most three changes to CLAUDE.md or the skills. Use only when the user explicitly asks for a retro.
---

# Retro

A retro turns what the journal shows into changes to the files that steer the work.

## 1. Scope

- Read `journal.md`. All its entries are the window of this round. No entries: say so and stop.
- Read the records of earlier retros in `retros/`, the three newest or as many as exist.
- Count the entries and how many there are of each `where`. With fewer than ten entries, say that the window is thin and ask whether to go on.

## 2. Cluster

Group the entries by what went wrong, not by topic. Five corrections of one note can be five different problems, and the same problem can show up in three topics.

For each cluster: its count, how many of its entries carry `(second ask)`, and whether an earlier retro already landed a rule for it.

## 3. Decide

Look at what earlier retros landed first:

- A rule whose cluster came back did not work. It is rewritten, moved one rung down, or removed.
- A rule in a file this round touches, for which neither the journal nor an earlier record gives a reason, is a candidate for removal. Rules cost attention, and a file that only grows stops being read.

Then at most three landings, taken from the largest clusters and from the ones that recurred. Each lands on the first rung that has not already failed:

1. **Prose** in the file that owns the rule: `CLAUDE.md` for something that applies all the time, the skill for something that belongs to one step.
2. **A step or a guard in a skill**, when prose was tried and the cluster came back.
3. **Removal** of a rule that the journal shows costing more than it prevents.

Fewer than three is fine. A cluster with one entry is usually left alone.

## 4. Propose and stop

One section per proposal, removals first. Each stands on its own:

- the cluster in plain words, and its count;
- one entry quoted;
- the rung, the file, and the exact text that would be added, changed or removed;
- a recommendation.

Close with the clusters that are left alone, one line each.

Then stop. The user answers per proposal: approve, change, or drop.

## 5. Land

Make the approved changes, following the `harness` skill.

## 6. Record

Write `retros/YYYY-MM-DD.md`, short:

- one line under the title: the dates of the window and the number of entries;
- a table of the clusters: cluster, count, outcome;
- what was landed, with rung and file, and what was removed;
- what was left alone and why;
- questions the next round should answer;
- under a last heading, the entries of this round, copied unchanged.

Then empty `journal.md` down to its title and first line. The entries now live in the record.

Hand back what was landed, what was removed and the path of the record.
