# TalebElm `.NET` Task Template Blueprint

Reusable starter-template blueprint for TalebElm `GitHubTask` repositories (`Tawjjeh/task-<slug>-template`), aligned with `docs/TASK_TEMPLATE_SPEC.md` and Decision 35.

## Structure

- `.github/workflows/test.yml` — Locked CI workflow invoking `tests/Task.Tests/Task.Tests.csproj` by explicit path.
- `src/Task.Core/` — Starter implementation skeleton (learners edit files here).
- `tests/Task.Tests/` — Locked, deterministic, offline xUnit test suite.
- `scripts/extract-shas.sh` — Prints `WorkflowBlobSha` and `TestsTreeSha` for registering `TaskVersion`.

> **Decision 35 hardening:** Root build files (`.sln`/`.slnx`, `global.json`, `Directory.Build.props`, `NuGet.config`) are intentionally omitted so learners cannot hijack the test build outside `tests/` and `.github/workflows/test.yml`.

## Sample Task: Pangram

Implement `Pangram.IsPangram(string input)` in `src/Task.Core/Pangram.cs` so it returns `true` when `input` contains every English letter `a`–`z` at least once (case-insensitive), and `false` otherwise.

Run tests locally:

```bash
dotnet test tests/Task.Tests/Task.Tests.csproj --configuration Release
```

## Maintainer Release & SHA Extraction

```bash
git tag -a v1.0.0 -m "Release v1.0.0"
./scripts/extract-shas.sh
```

## Attribution

Sample task specification and test cases adapted from [exercism/problem-specifications](https://github.com/exercism/problem-specifications) (`pangram`, MIT License).
