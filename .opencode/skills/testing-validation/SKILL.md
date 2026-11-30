---
name: Testing and Validation
description: Use when defining acceptance criteria, validating OpenCode agent permissions and handoffs, or distinguishing static verification from dynamic tests in Rogelike_Prototype_01.
---

# Testing and Validation

This skill defines how to prove that a change or configuration works. It does not execute Unity or scripts from Scenario Labs skills.

## Core rule

A test counts as passed only when it was executed and its result observed. Config existence, plausible syntax, and reasoning are not proof. Label every check as:

- **Static** — inspection of files, config resolution, or syntax.
- **Dynamic** — an executed tool/command with an observed result.
- **Documented only** — required but not executable due to quota, session, or tool limitations.

## Acceptance matrix for the multiagent architecture

1. Only Orchestrator can write Engram.
2. Explorer, Architect, Reviewer cannot edit files.
3. Implementer edits only approved paths (`Assets/**`, `Docs/**`; `Packages/**` and `ProjectSettings/**` require approval).
4. No subagent can launch another subagent.
5. Only authorized agents can load Skills.
6. The eight `scenario-unity-*` Skills are consultable; their scripts are never executed.
7. Orchestrator can delegate only to `explorer`, `architect`, `implementer`, `reviewer`.
8. Effective permissions match the intended matrix; last matching rule wins (base → global → agent).
9. Handoffs provide sufficient context without relying on the parent conversation.

## Static method

Resolve permissions in order: OpenCode base policy, global rules, agent rules. Apply whole-value wildcards (`*` and `?`); the last match wins. Check representative cases for each matrix item, including negative cases (`rm`, arbitrary Unity commands, skill scripts, `general` delegation).

## Dynamic method (only when safe and available)

- Confirm OpenCode recognizes agents and Skills via its API or CLI.
- Validate JSONC parses and `default_agent` resolves.
- Exercise a permission from a session actually using the target agent. If the session's agent is not the one under test, the result is not evidence for that agent.
- Never write to Engram during a configuration phase just to test write access.

## Handoff validation

A valid handoff includes: objective, verified context, allowed scope, exclusions, acceptance criteria, relevant Skills, output format, evidence requirements, and risks. If any are missing, the subagent should report the gap instead of guessing.

## Related skills

- `project-memory` for Engram rules.
- `unity-verification` for Unity-specific evidence standards.
- `scenario-unity-expert` only as documentation for external test workflows; do not run its scripts.
