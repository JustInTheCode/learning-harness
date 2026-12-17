---
name: note-style
description: How a finished note is written, from voice and key points to code and what a sentence implies. Use before writing or changing the text of a finished note, even a single sentence.
user-invocable: false
---

# How a note is written

These rules hold for the finished note, whether it is rewritten as a whole or one sentence is changed after a correction.

## The text

- **Voice.** Third person, no "I", "we" or "you". Active voice, present tense. Every sentence names who acts. Who does what is usually the crux of these topics, and the passive hides it.
- **Prose.** Improve it aggressively. Short sentences, one idea per paragraph, repetition removed. As short as the content allows.
- **Readable on its own.** The reader has only the note, not the discussion it came from. Each term and label is explained where it first appears, or the note links to the note that explains it. Labels the whole note uses are introduced together near the start. An example uses only what the note has explained. A phrase from a discussion appears only once the note has said what it means.
- **Key points.** The note opens, under the title, with a section `## Key points`: about five lines stating what is worth remembering. This is what the user rereads in two years.
- **Code.** A snippet is as simple as it can be and still show the point. It is text in a fenced block, never an image. One statement per line and braces on their own lines, never a whole method on one line. A name says what the thing is for in the example and does not draw attention to itself. Each snippet compiles. Check it in the topic's `claude` folder.
- **Output.** Output shown next to a snippet comes from running it. Disassembly and benchmark output states the version of the runtime or tool and the settings that produced it, so that it can be regenerated and is not read as a permanent fact.
- **Diagrams.** As Mermaid blocks in the markdown, never as image files.
- **Open.** What the user has not understood yet or wants to come back to goes into a last section `## Open`, as a list. A point that is settled is removed from the list and its answer is worked into the text. When the list is empty, the section is removed.

## What a sentence implies

Before finishing, read each sentence that is not the user's own: what was added, reworded or explained. Ask what a reader would conclude from it beyond the claim. A general rule shown as a special case, or a rule for the usual case stated as if it always held: each is a wrong claim, even when every word is true.
