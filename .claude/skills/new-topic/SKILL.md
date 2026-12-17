---
name: new-topic
description: Create a new topic with its folder, an empty note, and its entries in the README index and courses.md. Use when the user asks for a new topic or starts on a subject that has no note yet.
argument-hint: <topic-name>
---

Create the topic `$ARGUMENTS`.

## 1. Settle the name

The folder name is lowercase kebab-case and names the subject, for example `recursion` or `stack-and-heap`. Convert what was given. If no name was given, ask for one.

## 2. Check that the subject has no note yet

Read the README index and the folder names at the root. If a note already covers this subject, or covers it under another name, say which one and ask whether the new material should extend that note instead.

## 3. Create the folder and the note

Create `<topic>/<topic>.md` containing only a title line, for example `# Recursion`. Create nothing else in the folder.

Do not add headings, a template or placeholder text. The user decides the structure of the raw note, and a template would decide it for them.

## 4. Add it to the README index

Add a line under the fitting theme in `README.md`, in the form `- [Recursion](recursion/recursion.md)`, without a description. Create the theme heading if none fits, and list the topic under two themes if it belongs to both. Remove the "No topics yet." line if it is still there.

## 5. Link the course chapter

Open `courses.md` and look at the course whose status is "in progress".

- If one chapter clearly matches the topic, add the link to that chapter line, `- [ ] Title -> [recursion](recursion/recursion.md)`, and tell the user which chapter was linked.
- If no chapter matches clearly, or no course is in progress, ask once which chapter this belongs to. "None" is a valid answer and means no entry in `courses.md`.

Leave the box unticked.

## 6. Report

Say in two or three lines what was created and which chapter was linked.
