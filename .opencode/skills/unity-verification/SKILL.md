---
name: Unity Verification
description: Use when verifying Unity 6000.6.7f1 / URP 17.6.0 / Input System 1.20.1 changes in Rogelike_Prototype_01, deciding what evidence is valid, or reporting compilation/test status honestly.
---

# Unity Verification

This Skill is the **single source of the verification tier** for `Rogelike_Prototype_01`. `AGENTS.md` only points here; do not restate the tier in agents or other Skills. Verification must be honest about what was actually executed. Never claim compilation, Play Mode or passing tests without evidence.

## Current verification tier

- **Phase 1 (current):** static verification only. No Unity, Unity MCP, Batch Mode, Play Mode, compilation, tests, or scripts from `.agents/skills/**/scripts/**`. Inspect files, diffs and configuration; check exact versions from `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json`.
- Compilation, Play Mode and Test Framework checks are **pending** until a safe execution path is approved. Report them as pending, not passed.
- A later phase change requires explicit approval; update this section as the only place that defines the tier.

## Safe checks

1. Read the exact file or asset involved; cite `path:line`.
2. Use the configured read-only Git commands with the literal `-c filter.lfs.process= -c filter.lfs.required=false` prefix. They disable LFS filters; no claim is made about whether `git-lfs` is installed.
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

## Version and routing caveats

- Scenario Labs Skills document Unity `6000.3.21f1` / URP `17.3`; this project uses `6000.6.7f1` / URP `17.6.0`. Treat them as reference only and verify every API against current official docs and the installed versions.
- Do not treat Cinemachine, Animation Rigging or VFX Graph as installed or absent from `manifest.json` alone. Check `Packages/manifest.json`, `Packages/packages-lock.json` and the effective project configuration; if effective configuration cannot be inspected in Phase 1, declare it pending.
- For the canonical Skill selection rules, use the single table in `AGENTS.md`; this Skill does not define routing.

## Relationship to other skills

- Defer Unity procedures to the matching `scenario-unity-*` skill. Do not copy its content here or execute its scripts.
- Use `testing-validation` for the agent/permission acceptance matrix and dynamic-vs-static test rules.
- Use `unity-csharp` for code conventions and API verification.
