# Installing the docgen-skill

The skill itself lives in this repo at `skills/docgen-skill/` (one folder containing `SKILL.md`, `references/`, and `assets/`). Installation is a copy operation: drop that folder where your agent looks for skills.

This document covers both **Claude Code** (which natively supports the SKILL.md skill format) and **OpenAI Codex CLI** (which does not natively load skills, but can be pointed at one via `AGENTS.md`).

---

## Claude Code

Claude Code auto-discovers any folder under `.claude/skills/<name>/` that contains a `SKILL.md` with a frontmatter `description`. The skill activates whenever the user's message matches what that description says it covers — for this skill, that means mentions of docgen, `.ds` files, the `doc/` directory, or requests about generating C#/C++/Java API documentation in Gehtsoft's style.

### Project-level install (recommended for repos that use docgen)

The skill is installed for that one repository only. Other Claude Code sessions outside it won't see it.

```bash
# from your project's repo root
mkdir -p .claude/skills
cp -r /path/to/this/repo/skills/docgen-skill .claude/skills/
```

Resulting layout:

```
your-project/
├── .claude/
│   └── skills/
│       └── docgen-skill/
│           ├── SKILL.md
│           ├── references/
│           └── assets/
└── ...
```

Commit `.claude/skills/docgen-skill/` if you want everyone working on the repo to share the skill.

### User-level install (recommended for general use)

The skill is installed for your user account globally and applies in every Claude Code session.

```bash
mkdir -p ~/.claude/skills
cp -r /path/to/this/repo/skills/docgen-skill ~/.claude/skills/
```

Resulting layout:

```
~/.claude/
└── skills/
    └── docgen-skill/
        ├── SKILL.md
        ├── references/
        └── assets/
```

### Verify

Start a Claude Code session and say something like *"set up docgen for this C# project"* or *"what tags does the .ds DSL support?"*. Claude should pick up the skill and start by reading `SKILL.md`.

If it doesn't, check:

1. The path — `SKILL.md` must be at `<...>/skills/docgen-skill/SKILL.md`, not nested deeper.
2. The frontmatter — the first lines of `SKILL.md` must be a YAML block with `name:` and `description:` fields. Don't edit them.

### Updating

Replace the directory with the new version:

```bash
rm -rf ~/.claude/skills/docgen-skill            # or .claude/skills/docgen-skill
cp -r /path/to/this/repo/skills/docgen-skill ~/.claude/skills/
```

### Uninstalling

```bash
rm -rf ~/.claude/skills/docgen-skill            # or the project-level path
```

---

## OpenAI Codex CLI

Codex CLI does **not** natively support the Anthropic SKILL.md skill format — it has no auto-discovery directory like `.claude/skills/`. What it does support is `AGENTS.md`, which Codex concatenates from `~/.codex/AGENTS.md` (global) plus any `AGENTS.md` walking from the project root down to the current working directory. See the [Codex AGENTS.md guide](https://developers.openai.com/codex/guides/agents-md) for current details.

The practical install pattern is therefore: **place the skill folder at a stable location, then add a short pointer in `AGENTS.md`** telling Codex to read `SKILL.md` when the user mentions docgen. The skill's progressive-disclosure design (SKILL.md tells the agent which reference to read for which task) still works — `AGENTS.md` is just the trigger.

### Global install (applies to every Codex session)

```bash
# Place the skill files at a stable, non-Codex-managed location.
# (Codex doesn't claim ~/.codex/skills/ — we just use it as a tidy home.)
mkdir -p ~/.codex/skills
cp -r /path/to/this/repo/skills/docgen-skill ~/.codex/skills/

# Add the trigger to your global AGENTS.md.
mkdir -p ~/.codex
cat >> ~/.codex/AGENTS.md <<'EOF'

## docgen documentation skill

When the user mentions docgen, `.ds` files, the `doc/` directory, or asks about generating C#/C++/Java API documentation in Gehtsoft's style, read `~/.codex/skills/docgen-skill/SKILL.md` and follow the dispatch instructions there. SKILL.md tells you when to load each reference (`references/project-files.md`, `references/ds-format.md`, `references/source-extraction.md`) and which scaffold under `assets/` matches the user's workflow.
EOF
```

### Project-level install (one repo, no global change)

If you only want the skill for one project:

```bash
# from your project's repo root
mkdir -p .codex/skills
cp -r /path/to/this/repo/skills/docgen-skill .codex/skills/
```

Then add (or extend) `AGENTS.md` at the repo root:

```markdown
## docgen documentation skill

This project uses Gehtsoft's docgen for documentation. When the user
mentions docgen, `.ds` files, the `doc/` directory, or asks about
generating API documentation, read `.codex/skills/docgen-skill/SKILL.md`
(relative to repo root) and follow its dispatch instructions for which
references and scaffold to load.
```

(`.codex/skills/` is just a convenient name; Codex doesn't claim it. Use any path you like — adjust the `AGENTS.md` reference to match.)

### Verify

Start a Codex CLI session and ask *"set up docgen for this C# project"*. Codex should respond by reading `SKILL.md` first. If it doesn't, the most common cause is that Codex didn't load `AGENTS.md` — confirm `AGENTS.md` is at one of the expected paths (`~/.codex/AGENTS.md`, repo root, or anywhere walking down to your current directory).

### Updating / uninstalling

Same shape as the Claude Code instructions — replace or remove the `docgen-skill/` folder. If you uninstall, also remove the docgen-skill section from `AGENTS.md`.

### Caveat

Codex's loading model is not the same as Claude Code's: there's no automatic relevance gating, so the AGENTS.md snippet is always part of the prompt. This is normally fine (the snippet is small and tells Codex *when* to dive in), but if you have a heavy AGENTS.md you may want to keep the docgen-skill section terse, as written above.

---

## Other agents

Any agent that supports markdown-based instruction files plus tool-use over the local filesystem can use this skill the same way: drop the `skills/docgen-skill/` folder somewhere stable, then point the agent at `SKILL.md` through whatever instruction-loading mechanism it provides. The skill's content is plain markdown — nothing in it depends on Anthropic-specific runtime features.
