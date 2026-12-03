# AGENTS.md — Rogelike Prototype 01

> **Provisional instructions.** Initial working configuration; it does not define
> gameplay architecture, systems, folder structure or decisions not explicitly approved.

## Project

- Unity `6000.6.7f1`, URP `17.6.0`, Input System `1.20.1`; 3D first-person roguelike prototype.
- Engram project: `rogelike_prototype_01`. Run OpenCode from this directory so project-scoped memory applies.
- Early stage: do not assume unapproved architecture or conventions.
- Exact versions come from `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json`.

## Project documentation

- **Roadmap for agents:** `Technical_Roadmap_Action_Roguelike.md` (repository root). It records direction and dependencies: vision §1, EPICs 01–14 §3–16, methodology §17, execution order §18, agent workflow §19, open decisions §20. It is planning input, not implementation authorization.
- **Roadmap for humans:** `Technical_Roadmap_Action_Roguelike.pdf` (repository root). Read-only snapshot for the user; agents do not read it.
- **Current state:** `Docs/` holds implementation and state notes. Known: `Docs/FPS-Controller-Setup.md` (verified FPS controller state). Inspect `Docs/` before assuming a document exists.
- **Architecture and feature specs:** `Docs/Architecture/` does not exist today. `Docs/Features/` holds approved feature specifications; currently `Docs/Features/EP01-F01.1-Project-Structure.md` (FEATURE 01.1, documentation completed; physical materialization pending). Roadmap FEATURE entries are not specifications. Do not invent paths or create documents without an approved need.
- **Procedures:** specialized workflows and verification rules live in the single Skills table in this file; do not duplicate them here.

### Consult on demand

- Consult the roadmap only when the task depends on scope, dependencies or design intent. Governance, review-only work and mechanical fixes do not require it.
- Locate the heading with `grep` fijando `path: Technical_Roadmap_Action_Roguelike.md` (`## N.` for a section, `### FEATURE NN.M` for a feature) and read only that range. Do not load the whole file by default.
- Aplica la misma lectura por sección a Skills y documentos largos cuando el handoff no exija el archivo completo.
- If a task spans domains, read only the intersecting sections and expand only for a concrete dependency; state the dependency.
- If the roadmap conflicts with verified project facts or approved decisions, the fact or decision wins: record the discrepancy and ask the user; do not overwrite governance or approved architecture.

| Task domain | Roadmap |
|---|---|
| Foundation, scenes, testing, content pipeline | §3 (EPIC 01), §16 (EPIC 14) |
| Player, input, movement, attributes, health, inventory | §4 (EPIC 02) |
| Combat, weapons, abilities, pooling | §5 (EPIC 03) |
| Animation, first person, cameras | §6 (EPIC 04) |
| Enemies, AI, bosses, encounters | §7 (EPIC 05) |
| Procedural rooms, connections, campaign, seed, map | §8 (EPIC 06) |
| Run, progression, items, magic | §9–§11 (EPIC 07–09) |
| UI, HUD, map, rewards | §12 (EPIC 10) |
| Audio, VFX, environments, camera feedback | §13 (EPIC 11) |
| Game flow, save, settings | §14 (EPIC 12) |
| Vertical slice | §15 (EPIC 13) |
| Methodology, order, open decisions | §17–§21 |

For player/controller work, also read `Docs/FPS-Controller-Setup.md`; it describes the verified current state, not the target. For UI tasks, read §12 and open §7/§8 only if the UI consumes their data contracts.

## Working principles

- Inspect current state before modifying; preserve unrelated work.
- Prefer small, incremental, reversible changes; stay inside the approved scope.
- Treat independent research as separate context; exploration is not an approved decision.
- Ask before destructive changes, asset deletion, major restructuring, package changes or global config changes.
- Do not commit unless asked. Report results honestly, distinguishing verified / not verifiable / inferred; cite `ruta:línea` or range and the inspection scope, and label estimates as estimates.
- Distinguish configuration (registered or configured), availability (usable in the environment) and effective use (code, scenes or flow actually use it); they are not interchangeable.
- Do not repeat an inspection, search or documentation query already covered by another agent or by evidence verified earlier in the same task. Reuse valid evidence; re-check only if the state may have changed, the evidence was partial, or independent review is required. If you verify something independently, declare the reason and scope; never present what you received as your own verification.
- Do not claim quantified improvements (tokens, cost, performance) without real measurements. Establishing a consumption/performance baseline is separate work, outside the acceptance criteria of a documentation-only change.

## Safety boundaries

- Approved edits are limited to the nine governance files: this file, the five `.opencode/agents/*.md`, and `.opencode/skills/{project-memory,unity-verification,unity-csharp}/SKILL.md`.
- Never edit `.opencode/opencode.jsonc`, `.agents/**`, `.git/**`, `Packages/**`, `ProjectSettings/**`, `Assets/**` or `Docs/**` from governance tasks; Implementer owns `Assets/**` and `Docs/**` within an approved handoff.
- A permission rule does not guarantee a runtime tool. If `edit` is unavailable, report the work as pending; never bypass it with shell, `execute` or other write paths.
- Obtain explicit approval before package changes, destructive operations, commits or phase changes.
- `read_paths` is a declarative governance constraint, not a runtime barrier: the effective read permission is global, while `external_directory` access stays denied. A read outside `read_paths` is a governance finding, not a technical impossibility.
- Every `grep`/`glob` must set `path` to a file or directory inside `read_paths`; never use `path: '.'`, the project root or the default cwd. This is a declarative rule of procedure and traceability, not a runtime barrier. If a search returns matches outside `read_paths`, discard them as evidence, declare the pattern and `path` used, and repeat the search scoped; if that evidence is necessary, request an extension per the `read_paths` rule above — never treat it as implicit authorization.
- A runtime `ask` confirmation (for example on `Packages/**` or `ProjectSettings/**`) does not replace explicit Orchestrator approval. If the runtime asks, stop and report; do not interpret it as approval.

## Roles

- **Orchestrator** (`mode: primary`): plans, delegates, integrates, enforces limits; sole Engram writer; sole editor of the nine governance files, within the task-authorized subset. Edits governance files personally; never delegates that edit to Implementer, whose write paths do not cover them.
- **Explorer**: read-only evidence gathering; never invokes Skills, reads them via `skills_read_paths`.
- **Architect**: read-only design, alternatives, risks and acceptance criteria; no Engram writes or delegation.
- **Implementer**: only subagent editing `Assets/**` and `Docs/**`; `Packages/**`/`ProjectSettings/**` need explicit approval.
- **Reviewer**: independent read-only verification; no fixes, no Engram writes; verifies the modified files and acceptance criteria directly, not only the Implementer's report. Details: `.opencode/agents/*.md`.

## Verification tier

- **Fase 1 vigente:** verificación estática. La definición completa del tier, la evidencia y los límites viven solo en `.opencode/skills/unity-verification/SKILL.md`.
- No restatures aquí reglas de compilación, Batch Mode ni pruebas; los agentes remiten a esa Skill.

## Handoff and report

Every handoff states exactly these ten fields: Objetivo; Contexto verificado; Alcance permitido; `allowed_paths`; Fuera de alcance; Criterios de aceptación; `skills_required`; `skills_optional`; `skills_read_paths`; `skills_forbidden`. Missing fields are reported as gaps.

- `Alcance permitido` declares `read_paths` (files/directories the agent may inspect, including files it may edit) and the permitted actions. Reading authorization never grants writing; the permitted Git commands do not extend `read_paths`.
- `allowed_paths` lists only paths the agent may modify for this task, within its role permissions: `[]` for Explorer, Architect and Reviewer; only approved write paths for Implementer and Orchestrator.
- If a needed file is outside `read_paths`: do not read it; report the path, the reason and the question it answers; wait for explicit Orchestrator authorization; only then inspect it. If denied, declare the limitation and conclude only from available evidence. No self-expansion of scope.
- The handoff carries references and brief facts, not content: do not paste whole files, logs or full reports. If a subagent needs the content, it re-reads it from `read_paths`. `read_paths` is declarative — it does not technically block a read; deviations are declared and never become authorized by the act of reading.
- If a handoff points to `AGENTS.md` or another canonical source, include that source in `read_paths`. For the Reviewer, `read_paths` includes the modified files, the sources of the acceptance criteria and the Git diff/status needed.
- After consolidating instructions, verify that pointers to sections, line numbers and canonical sources still resolve to the intended content; update a pointer if its target moved. A stale pointer is a finding.
- A Skill is loaded by one path only: invoked with `skill` or read literally from `skills_read_paths`, not both, unless the handoff explicitly justifies it. There is no rigid line limit; the handoff is the minimum sufficient context. An orientative budget may be cited but is not a rejection criterion.
- Agents return a common 7-field format: `Resultado`; `Evidencia`; `Hallazgos` (with the verified / inferred / not-verifiable classification); `Decisiones pendientes`; `Riesgos`; `No verificable`; `skills_read` (Explorer) or `skills_loaded` (others) with omission justifications. Role extensions: Architect adds `Alternativas y trade-offs`; Implementer adds `Diff` and `allowed_paths` used; Reviewer adds `Veredicto` (`pass` / `pass con reservas` / `fail`) and severity; Orchestrator adds agents used and why, verified vs received, and declared deviations.

## Single Skill routing table

Legend: "Obligatoria" is a domain requirement. Explorer satisfies it with literal reads from `skills_read_paths`; it never invokes the `skill` tool. Subagents never load `project-memory`. Use the canonical IDs; a missing Skill is a gap to report, not a reason to invent one. Discovering a Skill (ID/name/description) does not authorize reading its content or invoking it: `skills_read_paths` authorizes literal reading; invocation requires the `skill` tool allow plus declaration in the handoff. A Skill is not read and invoked in the same task unless the handoff explicitly justifies it. `skills_read_paths` uses the short canonical ID; expand it to `.opencode/skills/<ID>/SKILL.md` or `.agents/skills/<ID>/SKILL.md` according to the Skill's actual location. A row applies only when the task genuinely requires that domain — its presence never implies automatic reading or invocation for every Unity task.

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
| Editor automation / batch / CLI / Test Framework / MCP | scenario-unity-expert (solo referencia documental; Fase 1 no ejecuta) | unity-editor-workflows, unity-verification | scenario-unity-expert | Solo referencia documental cuando la tarea lo requiere; no lectura ni invocación automática en toda tarea de Unity. No ejecutar scripts, Batch Mode, CLI ni MCP; verificar APIs contra `6000.6.7f1`/URP `17.6.0`; la Skill asume `6000.3.21f1`/macOS |
| Persistencia Engram | project-memory — solo Orchestrator | Ninguna | no aplica | Prohibida escritura por subagentes |

## Engram: principle

Engram holds durable, verified project knowledge, not a progress log or substitute for code/Git/docs. Only the Orchestrator writes; subagents are read-only. Subagents have the Engram read tools allowed by configuration (`mem_context`, `mem_search`, `mem_get_observation`, `mem_current_project`) but must not use them on their own initiative or to repeat context already delivered in the handoff; if a handoff authorizes a concrete query, they stick to it. Writing remains prohibited for them. Operational procedure, save format, topic lifecycle, privacy and session rules live only in `.opencode/skills/project-memory/SKILL.md`.

## Git and files

Never discard or revert user changes, stage, commit, push or alter history without authorization. Use only these literal read-only commands when Git inspection is needed:

- `git -c filter.lfs.process= -c filter.lfs.required=false status --short --branch`
- `git -c filter.lfs.process= -c filter.lfs.required=false diff --stat --no-ext-diff --no-textconv`
- `git -c filter.lfs.process= -c filter.lfs.required=false diff --no-ext-diff --no-textconv`
- `git -c filter.lfs.process= -c filter.lfs.required=false diff --cached --stat --no-ext-diff --no-textconv`
- `git -c filter.lfs.process= -c filter.lfs.required=false log --oneline -n 20`
- `git -c filter.lfs.process= -c filter.lfs.required=false show --stat --oneline --no-ext-diff --no-textconv HEAD`

The filter prefix disables LFS filters; no claim is made about whether `git-lfs` is installed. Agents other than Explorer may refer to this section instead of copying the commands; if a handoff or Skill shows a variant, do not run it — copy one of these commands literally.

## Sources and updates

Use Context7 for current official docs, then confirm against the exact installed versions. Scenario Labs Skills (`6000.3.21f1`, URP `17.3`) are reference material only; their scripts are never executed. The verification tier is defined only in `unity-verification`; this index must not acquire a second Skills table.
