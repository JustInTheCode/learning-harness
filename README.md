# learning-harness

A setup for studying software engineering with [Claude Code](https://claude.com/claude-code): a `CLAUDE.md` and ten skills that turn course chapters into notes the user wrote and understood, and that are revised from the corrections the user makes.

It is a template. The repo holds the rules and the tooling, and no notes.

## The idea

The user does the learning. Claude discusses, checks and records, and writes a note only from what the user wrote first.

- The user writes a raw note from memory. Until then Claude does not volunteer a summary of what was found, because writing from memory is the point of the raw note.
- Claude reviews the claims in the raw note and ignores its wording. What only an experiment can settle is listed first, and the user decides what gets run.
- The rewrite into a finished note may not drop a claim, add one of its own, or change how strongly one is stated.
- The code behind a verified claim stays in the repo, with the command to run it again.

## How a chapter goes

| Step | Who | Skill |
|---|---|---|
| Do a course chapter | the user | |
| Name the topic | the user | `/new-topic` for a new subject |
| Discuss, and tinker if wanted | both | `/new-sln`, `/new-benchmark` |
| Write a raw note from memory | the user | |
| Review the claims, discuss until settled | Claude, then both | `/review-note` |
| Rewrite into the finished note | Claude | `/write-note` |
| Tick the chapter | Claude, on the user's word | `/complete` |
| Commit | Claude, on the user's word | `/commit` |

Not every chapter gets a note. No note is a good outcome.

## Why it is built this way

**Two logs, written at the moment.** Sessions are often weeks apart and a long session gets summarised, so what is not written down when it happens is lost. `<topic>/claude/findings.md` records the subject: what was verified by running, what was looked up and where, what was only explained, and every claim that was corrected. `journal.md` records the work: each time something Claude produced was corrected, or the process got in the way.

**The harness changes through a retro, not on the spot.** A journal line says what happened and proposes no fix, because a rule written at the moment of one correction generalises from a single case. `/retro` reads the journal, groups the entries by what went wrong, and proposes at most three changes to `CLAUDE.md` or the skills. A rule from an earlier retro whose problem came back is rewritten, turned into a step of a skill, or removed. Rules that nothing gives a reason for are candidates for removal, since a file that only grows stops being read.

**One owner per rule.** A habit that applies all the time goes into `CLAUDE.md`. Something that starts at a recognisable moment and ends with a result goes into a skill. The `harness` skill holds these rules and is loaded before any of the files is changed.

**Whose code is whose.** A topic has a `playground` folder that belongs to the user and may be a mess, and a `claude` folder with one small project per check. Claude's checks never go into the playground, and Claude does not tidy it unless asked.

**A note is placed by its subject.** Topics sit flat at the root and are grouped only in the index below, so a subject that a second course returns to extends the existing note.

**Tangents are named once.** When the discussion leaves the topic, Claude says so and the user decides. The repo keeps no list of open topics.

## What is in the repo

| Path | What it is |
|---|---|
| `CLAUDE.md` | The standing rules: layout, process, the two logs, how to answer |
| `.claude/skills/` | The ten skills |
| `terminology.md` | Terms with an agreed meaning, empty at the start |
| `courses.md` | The planned courses with chapter checkboxes, empty at the start |
| `journal.md` | The log for the work, empty at the start |
| `Directory.Build.props`, `Directory.Packages.props`, `nuget.config` | Settings shared by all .NET projects |

## Using it

It needs Claude Code and the .NET SDK for the target framework in `Directory.Build.props`. The playground templates are set up for Rider.

1. Replace the marked paragraph at the top of `CLAUDE.md` with who you are, what you study and why.
2. Read the section "Tangents and depth" in `CLAUDE.md`. It is written for someone who digs too deep and wants to be stopped. Change it if that is not you.
3. Add your courses to `courses.md`.
4. Replace everything in this file above "Topics" with a line or two about your repo.
5. Start a session and run `/new-topic <name>`.

The process does not depend on a language, but the playground does. To use another language than C#, replace these parts:

- the skills `new-sln` and `new-benchmark`,
- the section "The playground" and the three build files in the layout in `CLAUDE.md`,
- `Directory.Build.props`, `Directory.Packages.props` and `nuget.config`,
- the build output entries in `.gitignore`.

## Licence

MIT, see [LICENSE](LICENSE).

## Topics

Grouped by theme. A topic can appear under more than one theme.

No topics yet.
