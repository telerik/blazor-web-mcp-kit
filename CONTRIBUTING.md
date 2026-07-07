# Contributing to Blazor.WebMcpKit

## Introduction

These guidelines exist to make your contribution experience smooth and to streamline the process of getting changes merged and released. Any contribution helps — even an issue report or a documentation fix.

Following these guidelines helps keep the pull request and review process efficient for everyone.

## Reporting Bugs

1. Always test against the most recent version of the package; the bug may already be fixed.
2. Search the [existing issues](../../issues) before filing a new one — it may already be reported.
3. Verify the bug is reproducible using the **Playground** project (`Blazor.WebMcpKit.Playground`). Include reproduction steps and, where possible, a minimal code snippet.
4. Confirm the **Chrome WebMCP origin trial** or the `chrome://flags/#web-model-context-protocol` flag is enabled, since the library depends on the Chrome `document.modelContext` API.
5. If the issue is clear and unlikely to require discussion, open a GitHub issue with:
   - Blazor render mode (Server / WebAssembly / Auto)
   - .NET version
   - Chrome version
   - A short reproduction (code snippet or link to a repo)
   - Expected vs. actual behavior

If you would rather fix the bug yourself, jump to [Code Fixes and Enhancements](#code-fixes-and-enhancements).

## Code Fixes and Enhancements

### 1. Log an Issue First

Before writing any code, open an issue describing the bug or enhancement. Check whether one already exists. If you plan to work on it yourself, say so in the issue — we can then give early feedback and prevent duplicated effort.

### 2. Set Up Your Development Environment

**Requirements:**

- [.NET 10 SDK](https://dotnet.microsoft.com/download) (or the version declared in `Blazor.WebMcpKit.csproj`)
- Chrome ≥ 150 with the WebMCP origin trial enabled or `chrome://flags/#web-model-context-protocol` set to _Enabled_
- (Optional) [Telerik WebMCP browser extension](https://www.telerik.com/blazor-ui/documentation/ai/web-mcp/extension) to connect an AI agent to the Playground

**Build the library:**

```bash
dotnet build Blazor.WebMcpKit/Blazor.WebMcpKit.csproj --configuration Release
```

**Run the Playground app:**

```bash
cd Blazor.WebMcpKit.Playground
dotnet run
# App is available at https://localhost:7189
```

**Pack the NuGet package locally:**

```bash
dotnet pack Blazor.WebMcpKit/Blazor.WebMcpKit.csproj --configuration Release
```

### 3. Fork and Branch

#### Fork the Repo, Then Create a Topic Branch

Do **not** work directly on the `master` branch of your fork. Create a descriptive topic branch for your change:

```bash
git checkout master
git pull upstream master
git checkout -b fix/schema-builder-nullable-default
```

This isolates your work and allows GitHub to automatically update your pull request when you push additional commits to the same branch.

#### Branch from `master`

Always branch from `master`. Do not open pull requests from `master` directly.

#### Keep Changes Focused

Each pull request should address a single issue or a tightly related set of changes. If your PR contains unrelated commits, we will ask you to split it up.

#### (Optional) Squash Your Commits

Before opening a PR, consider squashing your work into a small number of logical commits. See [GitHub's guide on interactive rebase](https://docs.github.com/en/get-started/using-git/about-git-rebase) for details.

### 4. Submit a Pull Request

Use [GitHub pull requests](https://docs.github.com/en/pull-requests/collaborating-with-pull-requests/proposing-changes-to-your-work-with-pull-requests/about-pull-requests). Open a draft PR early if you want feedback before the work is complete.

Target the `master` branch.

#### Write a Meaningful PR Description

A good PR description includes:

1. **Why** — the problem you are solving (assume the reviewer has no prior context)
2. **What** — a summary of your proposed change
3. **How** — a brief explanation of the implementation approach
4. **Testing** — how you verified the fix or feature works (Playground steps, browser version, etc.)
5. Any questions or trade-offs you want the team to discuss

PRs without at least items 1 and 2 will be sent back for clarification.

## Code Style

All contributions to `Blazor.WebMcpKit` should follow the conventions already used in the codebase:

**C#**

- Indentation: **4 spaces** (no tabs)
- Braces on their own line (Allman style)
- `var` for local variables where the type is obvious
- Prefer `private` over `internal` unless cross-assembly access is required
- Nullable reference types enabled — keep them green
- No trailing whitespace
- XML doc comments (`///`) on all public members
- Return early to avoid deep nesting

**JavaScript (`wwwroot/blazor-webmcp.js`)**

- `'use strict'` at the top of any new module
- 4-space indentation
- Single quotes for string literals
- No `eval`, no `innerHTML` assignments, no dynamic `<script>` creation

**General**

- Do not leave `TODO`, `FIXME`, or `HACK` comments in submitted code — resolve or open an issue instead
- Do not introduce new dependencies without prior discussion in the issue

## License

By contributing to Blazor.WebMcpKit you agree that your contributions will be licensed under the [Apache License 2.0](LICENSE).
