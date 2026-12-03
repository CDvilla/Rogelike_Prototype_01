---
name: Project Memory (Engram)
description: Use when deciding what project knowledge to persist in Engram, how to search it before substantial work, or how to hand off memory duties to the Orchestrator. Applies to Rogelike_Prototype_01.
---

# Project Memory

Engram holds durable project knowledge for `rogelike_prototype_01`. It is not a progress log, todo list, or substitute for code, Git, or docs. `AGENTS.md` states the principle; **this Skill is the single operating procedure** for Engram. Other files must cite this Skill instead of restating the procedure.

## Roles

- **Orchestrator** is the only agent allowed to write. Subagents have read-only Engram access by permission rule.
- Subagents must never call a write tool. If they conclude something deserves persistence, they report it in their result and the Orchestrator decides.

## Before substantial work

1. Use `mem_context` for recent sessions when starting a substantial task or resuming after a gap.
2. Use `mem_search` with concrete keywords (system name, error text, file name) when the task may depend on prior decisions, conventions, incidents, or files you do not yet understand.
3. `mem_get_observation` for any promising result.
4. Verify the remembered fact against current code before relying on it.

Do not repeat a query whose verified result is already in the current task context. Do not skip a query when its answer could change the plan, and after a compaction re-query any decision-critical detail the summary did not preserve. Retrieving a relevant historical decision takes precedence over saving one call.

## What to persist

Only: decisions with rationale, non-obvious bug root causes, recurring Unity/URP/Input System constraints, established conventions, configuration choices, stable user preferences, and discoveries that would be costly to reconstruct.

Do not persist: routine progress, task restatements, raw logs, stack traces, generated code, secrets, personal data, speculation, facts already in code/Git, test observations, or unrelated investigations.

## Save format

Use `title` (verb + object), `type`, `scope`, `topic_key`, and `content` with **What / Why / Where / Learned**. Keep it concise; use project-relative paths.

## Topic lifecycle constraint

Search the topic before saving. For the same `topic_key`, update the existing observation instead of duplicating it. **Gotcha:** in some adapter versions the write/update tools are not exposed in Code Mode. If no write tool is actually available, do not claim an update happened: report the intended change as pending and let the Orchestrator use the available interface. Do not invent tool calls.

## Sessions

The OpenCode adapter owns session start/end. Do not call `mem_session_start` or `mem_session_end`. Use a session summary only at an explicit handoff or closure.

## Privacy

Wrap sensitive text in `<private>...</private>`. Never store credentials, tokens, IP addresses, personal data, or absolute machine paths.

## Relationship to other files

- `AGENTS.md` = principle only; this Skill = procedure only. Do not recreate a second Engram manual in `AGENTS.md` or in an agent.
- For verification evidence standards, use `testing-validation`.
- For Unity-specific technical reference, use the relevant `scenario-unity-*` skill; its scripts are never executed.
