---
name: Unity C# Conventions
description: Use when writing or reviewing C# scripts for Rogelike_Prototype_01, checking API compatibility with installed Unity/URP/Input System versions, or deciding between runtime state and ScriptableObject data.
---

# Unity C# Conventions

Project versions: Unity `6000.6.7f1`, URP `17.6.0`, Input System `1.20.1`. Confirm them from `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json`; verify APIs with Context7 against those versions. Do not assume examples from older Unity versions still apply.

## Scope

This Skill covers only project-level C# conventions and verification discipline. Detailed Unity architecture and gameplay guidance lives in Scenario Labs Skills, which are documentation only: cite them, never execute their scripts or ask another agent to do so. This Skill does **not** define Skill routing; use the single table in `AGENTS.md`.

## Conventions

- Keep changes small, incremental, and reversible.
- Preserve existing style, naming, and folder placement; do not introduce a gameplay architecture that has not been approved.
- Distinguish serialized configuration (ScriptableObject / serialized fields) from runtime state. Do not persist transient state unnecessarily.
- Prefer explicit events or services over hidden global state; avoid static values that survive domain reload unless intentionally designed.
- When using Input System, verify action names and bindings against `Assets/InputSystem_Actions.inputactions`; do not infer bindings from code alone.
- If assembly definitions are involved, check `Assembly-CSharp.csproj` / `Assembly-CSharp-Editor.csproj` boundaries before moving code.
- Include or preserve `.meta` files for any moved/created asset; do not generate them manually without Unity.

## Verification

- Static checks only in Phase 1: paths, namespaces, using directives, serialization attributes and references.
- No compilation claim without an executed compile. Unity Batch Mode and Test Framework runs are out of scope until approved; see `unity-verification` for the single tier definition.
- Report unresolved version/API uncertainty explicitly.

## Related skills

- `scenario-unity-architecture` for ScriptableObject, events, save/load, Input System, domain reload, `.meta`, Git/LFS (reference `6000.3.21f1`; verify against installed versions).
- `scenario-unity-gameplay` for AI, physics, NavMesh, pooling, Netcode, audio.
- `scenario-unity-rendering-lighting`, `scenario-unity-shaders`, `scenario-unity-vfx`, `scenario-unity-animation` for their domains.
- `unity-verification` for evidence rules and `testing-validation` for acceptance checks.
