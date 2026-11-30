---
name: Unity Editor Workflows
description: Use for tasks involving the Unity Editor, scene/asset inspection, package manifests, ProjectSettings, Play Mode state, or Editor-vs-build differences in Rogelike_Prototype_01.
---

# Unity Editor Workflows

Project versions: Unity 6000.6.7f1, URP 17.6.0, Input System 1.20.1. Confirm them from `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json` before relying on any API.

## Current constraints

- No Unity MCP is used in this project. Do not propose it as a dependency, finding, or future phase.
- Unity Batch Mode is out of scope in this phase. Do not launch the Editor or run `-executeMethod`.
- Do not execute scripts under `.agents/skills/*/scripts/**`; those skills are documentation only.

## Safe workflow

1. Inspect the relevant asset, scene YAML, `.meta`, `Packages/manifest.json`, or `ProjectSettings/*.asset` with read tools.
2. Identify whether the change is an asset edit, a package change, a global settings change, or a code change.
3. Treat package changes and global ProjectSettings changes as requiring explicit approval under `AGENTS.md`, even though the Implementer can request them with `ask`.
4. Preserve unrelated work; never overwrite a file that contains changes outside the task.
5. Report verification using `unity-verification` standards; do not claim a bake, import, compile, or Play Mode result that was not executed.

## Decision guide

- Scene/prefab/asset layout → `scenario-unity-rendering-lighting`, `scenario-unity-vfx`, or `scenario-unity-animation` as appropriate.
- Gameplay systems → `scenario-unity-gameplay`.
- Editor automation, batch runs, Test Framework, CLI → `scenario-unity-expert` as documentation only.
- Architecture, save/load, Input System actions → `scenario-unity-architecture`.

Do not restate those skills here. Cite the relevant skill ID and add only project-specific facts.

## Related skills

- `unity-verification` for evidence rules.
- `unity-csharp` for code-level conventions.
- `testing-validation` for acceptance criteria.
