# learning

A self-study repo. It holds the user's notes on software engineering topics, the playgrounds they tinker in, and the list of courses they work through.

**Replace this paragraph.** Say who the user is, what they study and why. Claude reads it to judge what is worth going into and what a note is for.

A session here is usually one of: discussing a course chapter the user just did, tinkering in a playground, or turning what they learned into a note.

## Layout

```
CLAUDE.md
README.md              index of topics, grouped by theme
courses.md             planned courses with chapter checkboxes
terminology.md         terms with an agreed meaning
Directory.Build.props  target framework and settings shared by all projects
Directory.Packages.props  package versions shared by all projects
nuget.config           restricts package restore to nuget.org
journal.md             where the way of working went wrong, kept by Claude
retros/                one record per retro
<topic>/               one folder per topic, flat at the root
  <topic>.md           the note
  playground/          the user's: a solution to tinker in (only if they asked for one)
    <Topic>.sln
    <Topic>/
  claude/              Claude's (only once there is something)
    findings.md        the log for the topic
    README.md          how to run each project
    <Check>/           one project per check
```

- A topic's root holds the notes and at most two folders. `playground` is the user's and `claude` is Claude's, so that it is always clear whose code something is.
- Topic folders are lowercase kebab-case and sit directly at the root. There are no area folders, because most topics belong to more than one area. Grouping happens in the README index, where a topic can be listed under two themes.
- A topic can hold several notes that share one playground.
- **A note is placed by what it is about, never by the session or course it came up in.** What comes up while discussing another subject does not go into that subject's folder.
- One subject, one note. When a later course returns to a subject, the existing note is extended. Before creating anything, check the README index for a note that already covers it.
- A note that needs another note links to it and does not explain the thing again.

## The process per chapter

1. The user does a course chapter.
2. They open a session and name the topic: `/new-topic` for a new subject, or the name of the existing topic the chapter adds to.
3. They discuss the chapter here and tinker if they want. A playground comes from `/new-sln`, a benchmark project from `/new-benchmark`.
4. They write a raw note from memory, into the topic's note file.
5. `/review-note`, then discussion until the open points are settled.
6. `/write-note`. They read the result once and correct it.
7. `/complete`, whether or not a note was written.

The topic comes first, because the log needs the topic folder. If a discussion starts and no topic is set, ask once which topic it belongs to, before the first result worth keeping. A chapter the user already calls pure repetition needs no topic.

When work starts on a topic that already exists, read its notes and its `claude/findings.md` first, and bring up what is under "Open" in the notes.

Not every chapter gets a note. After the discussion the user decides between three outcomes: nothing worth writing down, a note on a new subject, or one new detail on a subject that already has a note (a few raw sentences added to that note). No note is a good outcome. Do not suggest writing about something the user already knows.

A note records what was worth writing down for the user. It is not a full treatment of its subject and is never measured against one.

Commit only when the user asks, through `/commit`. No other skill commits.

## Courses and topics are separate

`courses.md` tracks which chapters the user has done. Topics hold what they learned. The two are connected only by an optional link on a chapter line.

- A ticked chapter means the user is finished with it, including whatever they wanted to write about it. The tick comes at the end, through `/complete` or by the user's own hand, and only because they said so. Nothing else ticks a chapter.
- A chapter line gets a link when the chapter fed a topic. A chapter with a link and no tick is one the user is in the middle of, which is where they pick up after a gap. Several chapters, from different courses, can link to the same topic.
- A topic needs no chapter. A subject that came up outside any course, or as a tangent the user decided to follow, is a topic like any other and has no link in `courses.md`.

## Tangents and depth

The user follows every "but why" and has asked to be stopped.

When the discussion leaves the current topic, or goes deeper than the topic needs, say so in a sentence or two before following it, and let the user decide. Name it once. Do not repeat it if they choose to go on.

To judge a tangent:

1. Is it needed to understand the current topic? Then follow it, briefly.
2. Is it covered by a planned course? Check `courses.md` and name the course, section and lecture. Then it can be dropped with no record.
3. Otherwise: is it stable knowledge that changes how the user writes code? A useful test is whether it will still be true in ten years and in another language. If yes, they may add it to their own todo list. If no, it is dropped.

Never keep a list of open topics or todos in this repo. The user has their own todo list and does not want a second one. What is still unclear within a note is not such a list. It goes into the "Open" section of that note.

The usual case of too deep is an implementation detail that changes from one version of a runtime or a tool to the next. How the hardware and the operating system work is the opposite case and keeps its value.

## Two logs

Claude keeps two logs and writes to both at the moment something happens, not at the end of a session. A long session gets summarised and the detail is lost. The user reads neither.

- `<topic>/claude/findings.md` is about the subject: what was found out, and what turned out to be wrong.
- `journal.md` is about the work: where something Claude produced, or the way Claude works, went wrong.

A claim about the subject that was corrected goes to findings. A sentence in a note that was unclear goes to the journal.

### The log for a topic: claude/findings.md

Sessions are often weeks apart, and a review may happen in a different session than the discussion. The file has these sections. A section appears with its first entry.

- **Scope**: what the user said they plan to write about, and where the topic came from.
- **Verified by running**: the date, what was checked, how it was produced including the version of the runtime or tool and the settings, and the result. Name the project in the `claude` folder that produced it.
- **Looked up**: each fact taken from documentation or source, with where it is from.
- **Explained, not checked**: claims from the discussion that nothing was run or looked up for.
- **Corrections**: every claim about the subject that was made and later corrected, by either side, with what replaced it. The user's own early misunderstandings belong here too, because they are the likeliest places for an error in the raw note.
- **Left out of the note**: what was deliberately not put in, and why.
- **Review**: the outcome of a review of the user's note.

Before the user has written the raw note, do not volunteer what is in the file, for example as a reminder or a summary of what was found. Writing from memory is the point of the raw note. If they ask for something from it, give it to them.

### The log for the work: journal.md

`/retro` works from this file. One line per entry, the newest last:

```
YYYY-MM-DD · <where> · <topic or —> · <what happened, one line> [ (second ask)] [ (self)]
```

- **where**, one of four:
  - `review`: the user corrected something Claude produced, such as a note, a findings file or an answer.
  - `tooling`: a skill, a tool or the environment got in the way or gave a wrong result.
  - `decision`: a point about how to work was settled, with its reason.
  - `manual`: a grumble from the user about the process.
- **topic**: a topic folder, a skill, a file, or `—`.
- **(second ask)**: added when the user asks for the same thing a second time.
- **(self)**: added when Claude noticed it and not the user.

The line says what was produced, what was wrong with it, and what was asked instead. Describe what was said. No quote, no reasoning, no proposed fix: a rule written at the moment of one correction generalises from a single case. At most 400 characters. An entry is never edited afterwards.

Write the line in the same turn in which the correction is handled, and mention in a few words that it was journaled.

An entry:

- The user says a passage is unclear, wrong in emphasis, too long, or frames something the wrong way.
- The user has to ask for the same change twice.
- Claude did something the user did not expect or did not ask for.
- A skill's instructions led to a wrong result, or a tool failed in a way that cost time.
- A way of working was decided after discussion.

Not an entry:

- The user changes their mind about the subject, or misunderstands it.
- The user rewords their own text.
- Normal back and forth while a design is still open, where nothing Claude produced was wrong.
- Something Claude noticed and fixed that had no consequence.

## The code in the claude folder

Code that Claude writes to check a claim goes into the topic's `claude` folder, one small project per check, and stays there, so that a claim can be checked again later with a rerun.

- Do not add projects to the user's solution, and do not use their playground files as a check.
- Code that checks something about another topic goes into that topic's `claude` folder.
- `claude/README.md` says for each project what it shows and the exact commands to run it.
- A sequence of steps that depend on each other gets a script. Output that a script produces goes to an `out` folder, which git ignores.
- Throwaway checks that showed nothing worth keeping are not kept.

## The playground

The `playground` folder is the user's place to tinker and read output. It is allowed to be a mess. Do not tidy, rename or refactor it unless they ask. Snippets in a note are written for the note and are not copies of playground files.

A project gets its target framework from `Directory.Build.props` and its package versions from `Directory.Packages.props`. A project that depends on the behaviour of one .NET version pins it in its own `.csproj`.

The `new-sln` skill folder holds two templates: the master copy of the user's formatting settings, and a Rider workspace file that names their cleanup profile. When the user changes their formatting settings, update the master copy and copy it over the settings file of every playground. When they rename the cleanup profile, update the workspace template.

## Terminology

Use these terms with the meaning given here, in answers, notes and logs. When a term is agreed in a discussion, add it to `terminology.md`.

@terminology.md

## How to answer

- Short. Long dense replies lose the user.
- Cover every point of the user's message, and say plainly whether they understood something correctly or not.
- Use the user's own examples and types. Do not invent new example types when they already have some.
- Explain why a design is the way it is, not only how it behaves.
- When unsure, and a lookup can settle it, look it up before answering: the documentation, a spec, the source code. Name the source. "Not sure" is only an answer after trying and finding nothing.
- When a quick experiment can settle a question in the discussion, run it and say that it was run. In a review of the user's note, running things is proposed first.
- When the user answers many separate points at once after a long gap, restate each point before answering it. Otherwise answer normally.
- A question or a doubt about how something is set up is a request to discuss. Give a view and the options, and change nothing until the user agrees to a concrete change.
