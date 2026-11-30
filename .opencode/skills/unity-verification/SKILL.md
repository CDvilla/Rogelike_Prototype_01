---
name: Unity Verification
description: Use when verifying Unity 6000.6.7f1 / URP 17.6.0 / Input System 1.20.1 changes in Rogelike_Prototype_01, deciding what evidence is valid, or reporting compilation/test status honestly.
---

# Unity Verification

This project is an early-stage Unity prototype. Verification must be honest about what was actually executed. Do not claim that code compiles or tests pass without evidence.

## Current verification tier

- **Phase 1 (current):** no Unity Batch Mode, no Unity MCP, no scripts from `.agents/skills/`. Verification is static: inspect files, diffs, and configuration; check exact versions from `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json`.
- Compilation, Play Mode, and Test Framework checks are **pending** until a safe execution path is approved. Report them as pending, not passed.

## Safe checks

1. Read the exact file or asset involved; cite `path:line`.
2. Use the configured read-only Git commands. They disable LFS filters because `git-lfs` is missing in WSL.
3. Compare APIs against the installed versions. Use Context7 for current official documentation, then confirm the version matches the project.
4. For C# changes, check namespace/using consistency, serialization attributes, assembly definition boundaries, and `.meta` presence before claiming structural correctness.
5. Separate **verified** (checked with evidence), **not verifiable** (blocked by tooling/scope), and **inferred** (reasoning, not proof).

## Evidence required in a result

- Command or tool used and its outcome.
- File paths with line numbers.
- Exact version/setting values that justify a decision.
- Explicit limitations when something could not be run.

## Unity Batch Mode policy

Do not run Unity Batch Mode in this phase. A wrapper would need fixed paths and parameters, no arbitrary `-executeMethod`, and side-effect detection beyond `Library/` and `Temp/`; none of that is authorized yet. If a task requires it, stop and report the verification gap.

## Relationship to other skills

- Defer Unity procedures to the matching `scenario-unity-*` skill. Do not copy its content here.
- Use `testing-validation` for the agent/permission acceptance matrix and dynamic-vs-static test rules.
- Use `unity-csharp` for code conventions and API verification.
