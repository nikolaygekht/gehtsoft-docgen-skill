# Working in this repo

This is the **development workspace for the `docgen-skill` Claude Code skill** — not a typical application codebase. The artifact you ship is the contents of `skills/docgen-skill/`. Everything else (`evals/`, `test-output/`, `STATE.md`, `README.md`) exists to build, test, and document that artifact.

## Layout that matters

- `skills/docgen-skill/` — the installable skill: `SKILL.md`, three `references/*.md`, five `assets/*` scaffolds. This is what users copy into `.claude/skills/`.
- `evals/evals.json` — eval prompts + rubrics. Treat as the source of truth for skill behavior.
- `evals/fixtures/` — input files referenced by individual eval prompts (e.g. C# / C++ files with intentional flaws to fix).
- `STATE.md` — current iteration status. Read this before suggesting work; update it when iteration state changes.
- `test-output/` — gitignored. Where eval runs write their outputs.

## Eval workflow

Evals run as parallel subagents simulating fresh Claude sessions with the skill installed. Each subagent:

1. Receives one eval prompt's `prompt` field (never the `expected_output` — that's the rubric).
2. Reads `skills/docgen-skill/SKILL.md` and dispatches itself.
3. Writes outputs to `test-output/eval-N/` (one directory per eval).
4. Reports back briefly so we can grade against `expected_output`.

**Hard rule: eval subagents must NOT see `evals/evals.json`.** The `expected_output` field is the grading rubric — exposing it contaminates the test. When briefing a subagent, paste the user-facing prompt only and explicitly tell it not to read that file.

After a run, write findings to `test-output/REPORT.md` and update `STATE.md`'s iteration log.

## When modifying the skill

- If a change in `skills/docgen-skill/` invalidates an `expected_output` in `evals/evals.json`, update the rubric in the same change. Skill and rubric drift apart silently otherwise.
- Verified facts about docgen internals (parser behavior, merge semantics) are noted in `STATE.md` under "Verified facts" with file/line references into the docgen sources. Don't restate them in the skill without the same evidence.

## Conventions reused across iterations

- All eval/test artifacts go in `test-output/` (gitignored). Never write test artifacts elsewhere.
- Scaffolds in `assets/*` use `REPLACE_WITH_*` placeholders — never hardcoded project names or developer paths.
- The skill must be self-contained: no references to this dev workspace, no external project names, no developer-machine paths.
