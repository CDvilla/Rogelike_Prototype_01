# AGENTS.md — Rogelike Prototype 01

> **Provisional instructions.** Initial working configuration; it does not define
> gameplay architecture, systems, folder structure or decisions not explicitly approved.

## Project

- Unity `6000.6.7f1`, URP `17.6.0`, Input System `1.20.1`; 3D first-person roguelike prototype.
- Engram project: `rogelike_prototype_01`. Run OpenCode from this directory so project-scoped memory applies.
- Early stage: do not assume unapproved architecture or conventions.
- Exact versions come from `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json`.

## Working principles

- Inspect current state before modifying; preserve unrelated work.
- Prefer small, incremental, reversible changes; stay inside the approved scope.
- Treat independent research as separate context; exploration is not an approved decision.
- Ask before destructive changes, asset deletion, major restructuring, package changes or global config changes.
- Do not commit unless asked. Report results honestly, distinguishing verified / not verifiable / inferred; cite `ruta:línea` or range and the inspection scope, and label estimates as estimates.
- Distinguish configuration (registered or configured), availability (usable in the environment) and effective use (code, scenes or flow actually use it); they are not interchangeable.

## Safety boundaries

- Approved edits are limited to the nine governance files: this file, the five `.opencode/agents/*.md`, and `.opencode/skills/{project-memory,unity-verification,unity-csharp}/SKILL.md`.
- Never edit `.opencode/opencode.jsonc`, `.agents/**`, `.git/**`, `Packages/**`, `ProjectSettings/**`, `Assets/**` or `Docs/**` from governance tasks; Implementer owns `Assets/**` and `Docs/**` within an approved handoff.
- A permission rule does not guarantee a runtime tool. If `edit` is unavailable, report the work as pending; never bypass it with shell, `execute` or other write paths.
- Obtain explicit approval before package changes, destructive operations, commits or phase changes.

## Roles

- **Orchestrator** (`mode: primary`): plans, delegates, integrates, enforces limits; sole Engram writer; sole editor of the nine governance files, within the task-authorized subset.
- **Explorer**: read-only evidence gathering; never invokes Skills, reads them via `skills_read_paths`.
- **Architect**: read-only design, alternatives, risks and acceptance criteria; no Engram writes or delegation.
- **Implementer**: only subagent editing `Assets/**` and `Docs/**`; `Packages/**`/`ProjectSettings/**` need explicit approval.
- **Reviewer**: independent read-only verification; no fixes, no Engram writes. Details: `.opencode/agents/*.md`.

## Verification tier

- **Fase 1 vigente:** verificación estática. La definición completa del tier, la evidencia y los límites viven solo en `.opencode/skills/unity-verification/SKILL.md`.
- No restatures aquí reglas de compilación, Batch Mode ni pruebas; los agentes remiten a esa Skill.

## Handoff and report

Every handoff states exactly these ten fields: Objetivo; Contexto verificado; Alcance permitido; `allowed_paths`; Fuera de alcance; Criterios de aceptación; `skills_required`; `skills_optional`; `skills_read_paths`; `skills_forbidden`. Missing fields are reported as gaps.

- `Alcance permitido` declares `read_paths` (files/directories the agent may inspect, including files it may edit) and the permitted actions. Reading authorization never grants writing; the permitted Git commands do not extend `read_paths`.
- `allowed_paths` lists only paths the agent may modify for this task, within its role permissions: `[]` for Explorer, Architect and Reviewer; only approved write paths for Implementer and Orchestrator.
- If a needed file is outside `read_paths`: do not read it; report the path, the reason and the question it answers; wait for explicit Orchestrator authorization; only then inspect it. If denied, declare the limitation and conclude only from available evidence. No self-expansion of scope.
- Agents return `skills_loaded` (Explorer: `skills_read`) with justification for omissions, plus evidence, inspection scope, changes, verification, risks and limitations.

## Single Skill routing table

Legend: "Obligatoria" is a domain requirement. Explorer satisfies it with literal reads from `skills_read_paths`; it never invokes the `skill` tool. Subagents never load `project-memory`. Use the canonical IDs; a missing Skill is a gap to report, not a reason to invent one.

| Situación | Obligatoria | Complementaria | skills_read_paths | Prohibido / nota |
|---|---|---|---|---|
| Investigación | Ninguna | unity-editor-workflows | unity-editor-workflows/SKILL.md | Explorer no invoca Skills |
| Diseño arquitectónico / C# | unity-csharp | scenario-unity-architecture, unity-verification, testing-validation | unity-csharp, scenario-unity-architecture | `project-memory` en subagentes |
| Implementación C# | unity-csharp | unity-verification, testing-validation, scenario-unity-architecture | unity-csharp | No afirmar compilación en Fase 1 |
| Gameplay (IA, física, pooling, audio) | scenario-unity-gameplay | unity-csharp, unity-verification | scenario-unity-gameplay, unity-csharp | No cargar por familias |
| Input System | scenario-unity-architecture | unity-csharp | scenario-unity-architecture, unity-csharp | No asumir bindings sin leer `.inputactions` |
| Movimiento / controladores | scenario-unity-gameplay | scenario-unity-architecture si hay input | scenario-unity-gameplay, scenario-unity-architecture | Cargar ambas por defecto cuando hay input |
| Rendering / iluminación / URP | scenario-unity-rendering-lighting | unity-editor-workflows, unity-verification | scenario-unity-rendering-lighting, unity-editor-workflows | No copiar URP 17.3 como 17.6.0 |
| Shaders | scenario-unity-shaders | scenario-unity-rendering-lighting | scenario-unity-shaders | No afirmar resultado sin evidencia |
| VFX | scenario-unity-vfx | scenario-unity-shaders, scenario-unity-performance | scenario-unity-vfx | No dar VFX Graph por disponible sin verificar manifest, lock y configuración efectiva |
| Animación / cámaras / Timeline | scenario-unity-animation | unity-verification | scenario-unity-animation | No dar Cinemachine ni Animation Rigging por disponibles sin verificar manifest, lock y configuración efectiva |
| Rendimiento | scenario-unity-performance | unity-verification, testing-validation | scenario-unity-performance | No afirmar fps sin ejecución; sin Batch Mode |
| Verificación y pruebas | unity-verification, testing-validation | unity-csharp si aplica | unity-verification, testing-validation | No marcar compilación/tests como `pass` en Fase 1 |
| Depuración | unity-verification + Skill del dominio | testing-validation para regresión | según dominio | No mezclar investigación, corrección y revisión |
| Integraciones futuras | unity-csharp, unity-editor-workflows, documentación oficial | unity-verification | propias | No crear `api-integration` ni Skills nuevas |
| Persistencia Engram | project-memory — solo Orchestrator | Ninguna | no aplica | Prohibida escritura por subagentes |

## Engram: principle

Engram holds durable, verified project knowledge, not a progress log or substitute for code/Git/docs. Only the Orchestrator writes; subagents are read-only. Operational procedure, save format, topic lifecycle, privacy and session rules live only in `.opencode/skills/project-memory/SKILL.md`.

## Git and files

Never discard or revert user changes, stage, commit, push or alter history without authorization. Use only these literal read-only commands when Git inspection is needed:

- `git -c filter.lfs.process= -c filter.lfs.required=false status --short --branch`
- `git -c filter.lfs.process= -c filter.lfs.required=false diff --stat --no-ext-diff --no-textconv`
- `git -c filter.lfs.process= -c filter.lfs.required=false diff --no-ext-diff --no-textconv`
- `git -c filter.lfs.process= -c filter.lfs.required=false diff --cached --stat --no-ext-diff --no-textconv`
- `git -c filter.lfs.process= -c filter.lfs.required=false log --oneline -n 20`
- `git -c filter.lfs.process= -c filter.lfs.required=false show --stat --oneline --no-ext-diff --no-textconv HEAD`

The filter prefix disables LFS filters; no claim is made about whether `git-lfs` is installed.

## Sources and updates

Use Context7 for current official docs, then confirm against the exact installed versions. Scenario Labs Skills (`6000.3.21f1`, URP `17.3`) are reference material only; their scripts are never executed. The verification tier is defined only in `unity-verification`; this index must not acquire a second Skills table.
