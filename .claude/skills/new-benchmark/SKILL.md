---
name: new-benchmark
description: Add a BenchmarkDotNet project to a topic's playground. Use when the user wants to measure or benchmark something.
argument-hint: <topic-name> [project-name]
---

Arguments: `$ARGUMENTS`

The first word is the topic. The optional second word is a project name.

- `/new-benchmark stack` adds a project `StackBenchmarks` to the topic `stack`.
- `/new-benchmark stack ArrayVsList` adds a project `ArrayVsList`.

A benchmark gets a project of its own in `<topic>/playground`, next to the user's other projects.

## 1. Check the topic and derive the names

The topic folder must exist at the repo root. If it does not, say so and stop.

- `<Sln>` is the topic folder name in PascalCase: `stack-and-heap` becomes `StackAndHeap`.
- `<Proj>` is the second argument in PascalCase. Without a second argument it is `<Sln>Benchmarks`.

If `<topic>/playground/<Proj>` already exists, say so and stop.

## 2. Make sure the topic has a solution

If `<topic>/playground` does not exist or has no `.sln` file, create the solution the way `.claude/skills/new-sln/SKILL.md` does, with its formatting settings and its Rider file, but without the console project.

## 3. Check the BenchmarkDotNet version

The version for all projects is pinned in `Directory.Packages.props` at the repo root. Look up the available versions:

```
dotnet package search BenchmarkDotNet --exact-match --prerelease --format json
```

Pick the candidate by these rules, skipping any version that the comment in `Directory.Packages.props` records as failed:

- **Stable releases first.** If a stable release is newer than the pinned version, it is the candidate.
- **Previews only as a stopgap.** If the pinned version is itself a preview, because no stable release works on the current .NET version, a newer preview is the candidate when no newer stable release exists. If the pinned version is a stable release, ignore previews.

If there is no candidate, go on to step 4 with the pinned version.

If there is a candidate, switch to it without asking, and test it:

1. Change the version in `Directory.Packages.props`.
2. Do steps 4 and 5.
3. Run the new project once with `dotnet run -c Release`. This takes about a minute.
4. If the run passes, the new version stays. Update the comment in `Directory.Packages.props` if it describes a situation that no longer applies.
5. If the run fails, put the old version back, and record the failed version and the reason in that comment, so it is not tried again. Then build once more with the old version.

Tell the user in one line what happened: which version it switched to, or which version failed and why.

If the lookup fails, for example without network, say so and continue with the pinned version.

## 4. Create the project

Run from the repo root:

```
dotnet new console -n <Proj> -o <topic>/playground/<Proj>
dotnet sln <topic>/playground/<Sln>.sln add <topic>/playground/<Proj>/<Proj>.csproj
```

Replace the generated `.csproj` with:

```xml
<Project Sdk="Microsoft.NET.Sdk">

    <PropertyGroup>
        <OutputType>Exe</OutputType>
    </PropertyGroup>

    <ItemGroup>
        <PackageReference Include="BenchmarkDotNet"/>
    </ItemGroup>

</Project>
```

Replace the generated `Program.cs` with this, with `<Proj>` filled in:

```csharp
using BenchmarkDotNet.Running;

namespace <Proj>
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            BenchmarkRunner.Run<Benchmarks>();
        }
    }
}
```

Copy `${CLAUDE_SKILL_DIR}/Benchmarks.cs` to `<topic>/playground/<Proj>/Benchmarks.cs` and replace `__PROJECT__` with `<Proj>`.

If the user said what they want to measure, write the benchmark methods for it in place of the empty example.

If the benchmark needs a type from another project of the topic, add a project reference with `dotnet add <topic>/playground/<Proj>/<Proj>.csproj reference <topic>/playground/<Other>/<Other>.csproj`.

## 5. Verify and report

Run `dotnet build <topic>/playground/<Sln>.sln -c Release` and confirm it builds without errors. Do not run the benchmark, unless step 3 switched the version and needs its test run.

Report in two or three lines: what was created, and how to run it, which is `dotnet run -c Release` from the project folder, or the Release configuration in Rider.
