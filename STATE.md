# State

Current state of the docgen skill development. Updated as iterations happen.

## Iteration

**v1 — first draft.** Eval run on 2026-05-07 (5 parallel subagents, isolated output dirs). All 5 passed on file shape. One rubric bug fixed (eval 2 expected `net60`/`netstandard20`, skill correctly says `net80`). One skill gap fixed (added "Override a specific auto-generated method or property" recipe in SKILL.md after eval 4 had to invent a placeholder CRC suffix).

**v1.1 — coverage round.** Three new evals added on 2026-05-07 to cover claimed-but-untested workflows: source-comment authoring (C# / Doxygen) and diagnostic walkthroughs. All 3 passed.
- **eval 6 (csharp-doc-comments):** PASS. All 5 rubric items fixed. Surfaced `<paramref>`/`<typeparamref>` not in the recognized-tag list — added them to `references/source-extraction.md`. Also added a `cref` syntax note (no call expressions).
- **eval 7 (cpp-doxygen-comments):** PASS. All 4 rubric items fixed. No skill gaps surfaced.
- **eval 8 (diagnose-shadowed-content):** PASS with bonus. Diagnostic recipe in SKILL.md plus the new override section worked as designed — agent cited both.

**v1.4 — C# `///` authoring rules aligned to a real-project error-prevention doc** (2026-07-20). Reworked the "Authoring C# XML comments for docgen" subsection in `references/source-extraction.md` to match a battle-tested rule set from a live Gehtsoft repo (the `cs2ds` "prevent typical errors" guide). Net changes vs v1.3:
- **Reversed the cross-reference guidance.** v1.3 said "keep `<see cref>` as XML — cs2ds turns it into a `[clink]` link." Real-project evidence: inline `<see cref>` renders as **inert text with no working link** (and empties out for out-of-model targets). Now: use `[clink=Namespace.Type]text[/clink]` directly with a **fully qualified** target; reference params by name in prose instead of `<paramref>`/`<typeparamref>`. Updated the recognized-tags caveat line to match. (`<exception cref>` still resolves and stays.)
- **Refined the brief rule.** Now stated as "the brief is the first physical **line**; keep the whole brief sentence on one line, do not wrap it" (a wrapped opening sentence is cut at the newline) — sharper than v1.3's "first blank-line paragraph," and consistent with the existing multi-line-`@brief` awk check. Called out that it applies to each enum member too.
- **Added three rules:** (4) no angle brackets in prose — not even escaped — and no `->` arrows (spell out "greater than", "A to B"); `&amp;` for a literal `&`. (5) spell out `e.g.`/`i.e.` as "for example"/"that is" (trailing period confuses sentence splitting/brief detection). Added a worked example.
- **`SKILL.md`** "Verify the docs before shipping": added greps for inline `<see>`/`<paramref>`/`<typeparamref>` and for angle brackets/arrows/`e.g.`/`i.e.` in `///` prose.
- **Eval impact:** none invalidated. Eval 6 item 5 concerns valid `cref` *syntax* (still a correct fix); no rubric asserts `<see cref>` is the preferred cross-ref form. All examples kept self-contained (generic `MyLibrary.*`, no repo/commit/path leakage). Follow-up still open: add an eval locking in the `[clink]`-over-`<see cref>`, single-line-brief, and no-angle-brackets rules.

**v1.3 — real-project bug fixes** (2026-06-20). Seven issues found while authoring docs for a real project (logged in `DOCGEN_SKILL_BUGS.md`) fixed in the skill. All are authoring/transform gotchas the skill didn't document; no rubric invalidation (additions only). Changes:
- **`references/source-extraction.md`** — new "Authoring C# XML comments for docgen" subsection covering: (Bug 1) `<summary>` → `@brief` maps the *whole* summary, first blank-line-separated paragraph is the one-line brief, keep the first line plain text (inline markup / external `<see cref>` truncates or empties the brief), `<remarks>` is silently dropped; (Bug 2) use docgen BBCode `[c]`/`[i]`/`[b]` for formatting (XML `<c>`/`<i>`/`<b>` render on their own line or are dropped), keep `<see cref>`/`<paramref>` as XML; (Bug 3) never start a `///` line with `- `/`* ` (becomes a bullet — cs2ds preserves line breaks). Also caveated the recognized-tags list (`<remarks>` emitted nowhere, `<c>` renders poorly).
- **`references/ds-format.md`** — (Bug 3) line-leading `- `/`* ` becomes a list bullet in body text too; (Bug 4) `&` must be `&amp;` in `.ds` (single `&` emits unescaped, `&&` loses a char) while `<`/`>` stay raw — documented the asymmetry; (Bug 5) `@example` trims per-line leading whitespace, use `!` line-prefix or a markdown fence to preserve indentation; (Bug 6) `@width` is verbatim HTML so a bare number is pixels — use `%`, column proportions via `@col @width` on the header row; (Bug 7) `@see` runs render as an empty-description table, prefer a "See also" `@headline` + `@list`.
- **`SKILL.md`** — new "Verify the docs before shipping" task: the meta-lesson (verify generated `.ds` / rendered HTML, not just source) plus the deterministic grep/awk checks for each of the above.

**Markdown formatting support added** (same iteration). docgen's `simplified-text-syntax` (always set in these projects) enables a markdown-style syntax alongside BBCode; the skill previously documented BBCode only. Added to `references/ds-format.md` a new "Inline and block formatting: markdown or BBCode" section: the markdown reference (inline `**`/`//`/`__`/`~~`/`^^`/backticks, `#`–`####` headings, `<url>` / `[text](url)` / `[text]key` links, `*`/`-`/`0` lists, ```` ``` ````-fenced code with `+`/`-` expand-collapse, `|...|` tables with `!` header / ` >` full-width / `NN%,` column widths), an explicit equivalence table to BBCode, and a "BBCode-only features" list (code-style `[clink]` links, colors, `[sub]`, `[img]`, `[eurl]`, `[br]`/`[nil]`). Stated the two usage rules the user asked for: (a) match the style already established in the project/document; (b) prefer markdown for brand-new docs. Added in-place "markdown alternative" pointers at `@list`/`@table`/`@headline`, and updated the file intro. Confirmed the markdown syntax empirically against the published docgen docs (formatting pages) during this session.

**Self-sufficiency fix** (same iteration, on user feedback). Removed the two pointers that sent Claude to resources unavailable where the skill runs: the "canonical reference lives in `doc1/src/source/dsmodel.ds` / `bbcode.ds`" note (docgen's own doc sources don't ship to the user's machine) and a `dsmodel.ds` mention at the `@class` attribute list. Replaced with self-contained wording — the reference file *is* the source of truth. The skill must not depend on the docgen-install doc sources or on the public docs site; only `%docgen%/template/*.xsl` (genuinely needed at build time) may be referenced. See `[[feedback_skill_paths]]`.

Not yet done: no eval added to lock these in. Recommended follow-up — add evals exercising C# `///` authoring (paragraph/brief rule, BBCode, no line-leading dash), a `.ds` authoring eval (escaping `&`, `@example` indentation, `@width` percent, "See also" over `@see`), and a markdown-formatting eval (markdown chosen for new content; established BBCode style preserved when editing an existing BBCode doc).

**v1.2 — distribution prep** (2026-05-07). Workspace-level documentation added; no skill content changes.
- `README.md` rewritten for a public/human audience (links to `https://github.com/gehtsoft-usa/docgen` and `https://docs.gehtsoftusa.com/docgen/`, concrete "Ask Claude..." examples, calibration baseline).
- `CLAUDE.md` added — orientation for future Claude sessions working in this repo (eval workflow conventions, the rubric-contamination rule, `test-output/` is gitignored).
- `INSTALL.md` added — install paths for Claude Code (project-level + user-level via `.claude/skills/`) and OpenAI Codex CLI (via `AGENTS.md` pointer to a stable copy of the skill folder, since Codex has no native skill-discovery directory). Verified the Codex side against `https://developers.openai.com/codex/guides/agents-md`.

## What's done

### Skill content (`skills/docgen-skill/`)

- **SKILL.md** — three workflows (manual / C# auto / doxygen auto), the silent merge mechanism (verified against `parser/source/model/Root.cs` in the docgen sources), common-task playbook including the "Override a specific auto-generated method or property" recipe (added in v1), conventions, style notes.
- **`references/project-files.md`** — `project.proj` (MSBuild), `project.xml` (docgen config), `prepareproject.xml`, `preparesettings.xml`, `doc.bat` / `prepare.bat` / `clean.bat`. Annotated examples and common pitfalls.
- **`references/ds-format.md`** — full `.ds` DSL reference: `@group`, `@article`, `@class`, `@member`, `@param`, `@return`, `@exception`, `@declaration`, `@example` (with tabs and Mermaid), `@list`, `@table`, `@headline`, `@see`, `@note`, `@import`. BBCode reference (text styling, color, links, special tags, escaping).
- **`references/source-extraction.md`** — C# pipeline (`Asm2Xml` + `cs2ds` template), C++/Java pipeline (`doxygen` + `doxygen2ds` template), multi-language project layout, single-stage vs two-stage pattern tradeoffs, common gotchas. Recognized C# XML tag list now includes `<paramref>` and `<typeparamref>` plus a `cref` syntax note.
- **`assets/`** — five ready-to-copy scaffolds: `manual-only/`, `csharp-single-stage/`, `doxygen-cpp-only/`, `doxygen-java-only/`, `doxygen-multilang/`. All files use `REPLACE_WITH_*` placeholders.

### Eval suite (`evals/`)

- **`evals/evals.json`** — 8 eval prompts:
  1. scaffold-manual-only
  2. scaffold-csharp-auto
  3. ds-namespace-overview
  4. ds-class-with-selective-members
  5. scaffold-cpp-doxygen
  6. csharp-doc-comments (added v1.1)
  7. cpp-doxygen-comments (added v1.1)
  8. diagnose-shadowed-content (added v1.1)
- **`evals/fixtures/`** — input files used by some eval prompts: `Calc-with-flaws.cs`, `Point-with-flaws.h`, `Polygon-shadow.ds`.

### Workspace docs (added v1.2)

- **`README.md`** — public-facing description with concrete usage examples and links to the docgen repo + docs site.
- **`CLAUDE.md`** — orientation for future Claude sessions working in this repo. Documents the eval workflow conventions and the rule that eval subagents must not see `evals/evals.json`.
- **`INSTALL.md`** — install paths for Claude Code (project-level / user-level) and Codex CLI (via `AGENTS.md` pointer).

## Verified facts

- **Merge logic**: First-defined `@key` wins. Verified in `parser/source/model/Root.cs:169` (`processPartialClasses`). For `@class` blocks with the same key, members from the second block are merged into the first when their keys don't collide; for `@group` and `@member` the second is silently dropped. There is no warning or error on key collisions.
- **`<dg:source>` order is the merge precedence.** Hand-written first, auto-generated last.
- **Encoding default in the schema is windows-1252.** All Gehtsoft projects override to utf-8.

## Current version baseline

- **docgen:** 0.1.34. All scaffolds set `<DocGenVersion>0.1.34</DocGenVersion>`.
- **`Asm2Xml` `Mode` values supported:** `net472`, `net50`, `net60`, `net70`, `net80`, `net90`, `net10.0`. Note the dot in `net10.0` — pre-10 modes have no dot (`net90`, not `net9.0`); 10 and later do. Scaffolds default to `Mode="net90"`. References list the full set.

## What's next

1. **Optional polish:** add a worked path-depth example (`prepare/cpp/Doxyfile` → `INPUT=../../../include`) to `references/source-extraction.md`. Surfaced in eval 5 but not blocking.
2. **Baseline run** — re-run all 8 evals against a fresh agent *without* the skill, to confirm the skill is providing real lift over base behavior. Recommended before declaring v1 done.
3. **Description optimization** (later) — once the body is stable, run `/skill-creator`'s description optimizer to improve trigger accuracy.
4. **Package** — produce a `.skill` bundle for distribution.

## Open questions

_(none currently)_

## Resolved decisions

- **Evals grade on file outputs only** (2026-05-07). Dropped the "explain the merge rule in one sentence" requirement from prompts 3 and 4; expected_output trimmed to file shape only. Done.
- **Asm2Xml mode spelling** (2026-05-07): pre-10 modes omit the dot (`net90`, not `net9.0`); from .NET 10 the dot is kept (`net10.0`, not `net100`). Earlier draft used `net100` — corrected across STATE, both references, csharp scaffold project.proj, and assets README.
- **Eval 2 rubric: Mode for netstandard2.0** (2026-05-07): rubric updated from `net60` (or `netstandard20`) to `net80`, matching the skill's own recommendation in `references/source-extraction.md`. The earlier rubric was inconsistent with the skill content.
- **Override recipe added** (2026-05-07): SKILL.md now has a "How to override a specific auto-generated method or property" section explaining the CRC-suffixed key lookup. Surfaced by eval 4 — agent had no guidance on how to author a `@member` override and had to invent a placeholder key.
- **C# XML tag list expanded** (2026-05-07): `references/source-extraction.md` now lists `<paramref>` and `<typeparamref>` as recognized, plus a note that `cref` arguments must be member identifiers (`Foo(int)`) and never call expressions (`Foo(5)`). Surfaced by eval 6.
- **Codex install path verified** (2026-05-07): Codex CLI does not natively load Anthropic-style skills. The supported instruction-loading mechanism is `AGENTS.md` at `~/.codex/AGENTS.md` (global) or walking down from repo root. INSTALL.md uses an `AGENTS.md` pointer rather than trying to fit the skill into a Codex-native format.
