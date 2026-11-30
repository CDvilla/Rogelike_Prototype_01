# AGENTS.md — Rogelike Prototype 01

> **Provisional instructions.** This is the initial working configuration for the
> project. It may evolve as the project grows. It does not define gameplay
> architecture, systems, folder structure, or design decisions that have not been
> explicitly approved.

## Project

- Unity 6000.6.7f1, 3D first-person roguelike prototype.
- URP 17.6.0; Input System 1.20.1.
- Engram project: `rogelike_prototype_01`.
- Run OpenCode with this directory as the working directory so project-scoped
  memories and this file apply.
- The project is at an early stage. Do not assume a gameplay architecture or
  folder structure that has not been agreed.

## Working principles

- Inspect the existing state before modifying anything.
- Prefer small, incremental, reversible changes.
- Stay within the scope of the task the user requested.
- Ask before destructive or large-scale changes, asset deletion or major
  restructuring, relevant package changes, and global configuration changes.
- Do not commit unless asked.
- Report results and errors honestly.

## Unity changes

Normal, incremental, reversible changes to scenes, assets, scripts, packages,
and ProjectSettings are allowed when they are necessary for a requested task and
stay within the authorized scope.

Ask for confirmation before:

- Destructive edits or irreversible operations.
- Large-scale changes or major refactors.
- Deleting or significantly restructuring assets.
- Relevant package changes.
- Global configuration changes.

Always inspect the current state first. Preserve unrelated existing work and
avoid overwriting changes that are not part of the task. Verify that C# compiles
and report any errors or limitations.

## Context separation

- Do not assume that all conversations about this project are related.
- Retrieve memories only when they are relevant to the current task.
- Independent research — narrative, art references, market analysis, etc. —
  keeps its own context and must not be mixed with implementation work.
- Exploratory ideas are not official decisions. Do not turn them into
  architecture, conventions, or committed plans without explicit approval.

## Documentation and technical sources

- `AGENTS.md` contains permanent working instructions and general project
  references. Do not try to document everything here.
- Technical and design documentation can be organized later in `Docs/` when
  there is real content to document.
- When available, use Context7 to consult current, version-specific technical
  documentation.
- Prioritize official Unity and dependency documentation.
- Do not invent APIs or assume that examples from older versions are still
  valid. Verify against the installed versions.

## Persistent memory (Engram)

Engram stores durable project knowledge. It is not a progress log, a todo list,
or a substitute for source code, Git, or technical documentation.

### Before substantial work

1. Call `mem_context` for recent project memory.
2. Call `mem_search` with concrete keywords: system names, error text, file names.
3. Call `mem_get_observation` when a result looks relevant.
4. Verify remembered facts against the current code before relying on them.

### What to save

Save only when at least one is true:

- An architecture or design decision with its rationale and alternatives.
- A non-obvious bug root cause and its fix.
- A Unity, URP, or Input System constraint likely to recur.
- An established project convention or pattern.
- A configuration choice that affects future work.
- A stable user preference specific to this project.
- An important discovery that would be costly to reconstruct.

### What not to save

- Routine progress, task restatements, or "done" messages.
- Raw logs, stack traces, file dumps, or generated code.
- Secrets, tokens, credentials, or personal data.
- Speculation or unverified guesses.
- Facts already clearly represented in the code or Git history.
- Test memories in the live project database.
- Information from unrelated projects or investigations.

### Save format

Use `mem_save` with:

- `title`: verb + object, short and searchable.
- `type`: `bugfix`, `decision`, `architecture`, `discovery`, `pattern`,
  `config`, `preference`, or `policy`.
- `scope`: `project` by default. Use `personal` or `global` only for
  cross-project preferences.
- `topic_key`: stable lowercase slug, for example
  `architecture/player-movement`, `bug/input-action-leak`,
  `config/urp-renderer`.
- `content`:

  **What**: one sentence describing the conclusion.

  **Why**: the motivation, constraint, or failure that caused it.

  **Where**: project-relative files, scenes, or assets affected.

  **Learned**: gotchas, edge cases, and how it was verified.

Keep each observation concise. Do not paste large code blocks or asset dumps.
Prefer one observation per coherent conclusion.

### Topic lifecycle

- Search the topic before saving.
- Same topic: use `mem_update` on the existing observation, preserve still-valid
  facts, and record superseded information as history.
- New topic: use a new, distinct `topic_key`.
- Ambiguous identity: ask instead of duplicating or overwriting.
- If `judgment_required` appears, use `mem_judge` or `mem_judge_many`. Ask the
  user when confidence is low or the conflict involves architecture, policy, or
  a decision.

### Privacy

- Wrap sensitive text in `<private>...</private>`.
- Never store credentials, tokens, IP addresses, personal data, or absolute
  machine paths.
- Use project-relative paths in observations.

### Sessions

- The OpenCode adapter owns session start and end. Do not call
  `mem_session_end`.
- At an explicit handoff or closure, use `mem_session_summary` with Goal,
  Instructions, Discoveries, Accomplished, Next Steps, and Relevant Files.
- Do not create test observations in the live database.

## Git and file safety

- Treat the working tree as potentially containing user changes. Never discard,
  overwrite, or revert existing changes without explicit authorization.
- Inspect repository state before making changes.
- Git LFS is installed in WSL. Use the project's LFS-safe Git command
  conventions when inspecting repository state.
- Do not perform destructive Git operations or mutate repository history
  without explicit authorization.
- Do not stage, commit, push, or modify branches unless explicitly authorized.

## Provisional status

These instructions are a first provisional version. They may evolve as the
project grows. When something is unclear or not yet decided, ask instead of
assuming.
