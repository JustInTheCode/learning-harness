---
name: new-sln
description: Add a playground to a topic, which is a solution with one console project. With a project name, add another project to the topic's solution. Use when the user wants to tinker, write examples, or look at IL or assembly.
argument-hint: <topic-name> [project-name]
---

Arguments: `$ARGUMENTS`

The first word is the topic. The optional second word is a project name.

- `/new-sln stack` creates the playground for the topic `stack`, with one project named after the topic.
- `/new-sln stack foobar` adds a project `Foobar` to the topic `stack`. If the topic has no solution yet, the solution is created first and `Foobar` is its first project.

Everything this skill creates goes into `<topic>/playground`. A topic has exactly one solution. Further projects go into it.

## 1. Check the topic

The topic folder must exist at the repo root. If it does not, say so and stop.

## 2. Derive the names

- `<Sln>`, the solution name, is the topic folder name in PascalCase: `recursion` becomes `Recursion`, `stack-and-heap` becomes `StackAndHeap`.
- `<Proj>`, the project name, is the second argument in PascalCase. Without a second argument it is the same as `<Sln>`.

## 3. Decide what to create

- **`<topic>/playground` does not exist or has no `.sln` file:** do all steps below.
- **It has a `.sln` file and a project name was given:** if `<topic>/playground/<Proj>` already exists, say so and stop. Otherwise add only the project: skip the `dotnet new sln` command in step 4, and skip steps 6 and 7 unless the file they create is missing.
- **It has a `.sln` file and no project name was given:** say that the playground already exists and ask what the additional project should be called. Do not create a second solution.

## 4. Create the solution and project

Run from the repo root, with the names filled in:

```
dotnet new sln --format sln -n <Sln> -o <topic>/playground
dotnet new console -n <Proj> -o <topic>/playground/<Proj>
dotnet sln <topic>/playground/<Sln>.sln add <topic>/playground/<Proj>/<Proj>.csproj
```

## 5. Replace the generated files

Replace the generated `.csproj` with:

```xml
<Project Sdk="Microsoft.NET.Sdk">

    <PropertyGroup>
        <OutputType>Exe</OutputType>
    </PropertyGroup>

</Project>
```

Replace the generated `Program.cs` with this, with `<Proj>` filled in:

```csharp
using System;

namespace <Proj>
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
```

## 6. Copy the formatting settings

Copy `${CLAUDE_SKILL_DIR}/Playground.sln.DotSettings` to `<topic>/playground/<Sln>.sln.DotSettings`.

## 7. Switch on cleanup on save for Rider

If `<topic>/playground/.idea/.idea.<Sln>/.idea/workspace.xml` does not exist yet, create the folders and copy `${CLAUDE_SKILL_DIR}/workspace.xml` there. Never overwrite an existing one: it holds the user's personal Rider state for that solution.

## 8. Verify and report

Run `dotnet build <topic>/playground/<Sln>.sln` and confirm it builds without errors. Report in one or two lines what was created and the path of the solution.
