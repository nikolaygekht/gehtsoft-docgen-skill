# gehtsoft-docgen-skill

A Claude Code skill that teaches Claude how to set up, write, and debug documentation with [Gehtsoft's docgen](https://github.com/gehtsoft-usa/docgen) — the documentation tool used across Gehtsoft's libraries and tools.

With this skill installed, Claude understands the full docgen workflow: scaffolding new doc projects, authoring `.ds` source files, wiring up auto-generation from C#/C++/Java source comments, and diagnosing the quirks of docgen's silent merge between hand-written and auto-generated content.

## What is docgen?

[docgen](https://github.com/gehtsoft-usa/docgen) is a documentation generator. You write `.ds` source files in a tag-based DSL — `@group`, `@class`, `@member`, `@article`, with BBCode for inline formatting — and docgen renders them to HTML, CHM, or Markdown through XSLT templates. For library API docs, you don't have to hand-write everything: docgen ships extractors that turn C# XML doc comments (via `Asm2Xml`) and C++/Java sources (via `doxygen`) into auto-generated `.ds` files, which are then merged with whatever you wrote by hand.

If you've never used docgen before, the [docgen documentation site](https://docs.gehtsoftusa.com/docgen/) is the canonical reference for the tool itself.

## What this skill does for you

Once installed, Claude Code recognises mentions of docgen, `.ds` files, or a `doc/` directory and starts behaving like a docgen-aware collaborator. Things you can ask:

- **"Set up docgen for this C# library."** Claude picks the right scaffold (manual / C# auto-gen / C++ doxygen), drops `doc/` at the repo root, fills in the placeholders from your project, and tells you the next steps (`prepare.bat` → `doc.bat`).
- **"Write a namespace overview for `Foo.Bar` that lists the main classes."** Claude writes `src/ns/Foo.Bar.ds` with the right `@group`, `@key`, `@ingroup`, `@brief`, and `[clink=...]` cross-references, without breaking the auto-generated class pages.
- **"Document just the `Tessellate` method by hand — let auto-gen handle the rest of the class."** Claude knows about the silent first-wins merge: it writes a `@class` with only the members worth highlighting, and explains how to override a CRC-suffixed auto-generated member when you need to.
- **"My hand-written `@brief` isn't appearing — why?"** Claude walks the diagnostic recipe (search for the key, check `<dg:source>` order, look for CRC suffix mismatches) instead of guessing.
- **"Fix the XML doc comments in this C# class so they extract cleanly."** Claude knows which tags Asm2Xml recognises, that `<param name="...">` must match the parameter, that `<see cref="...">` takes a member identifier and not a call expression, etc.
- **"Set up auto-generation for my C++ library via doxygen."** Claude scaffolds `prepare/cpp/` with the right `Doxyfile` (XML on, HTML off, paths resolved), the `Doxygen` and `Prepare` MSBuild targets, and the `doxygen2ds` invocation.

## Coverage

The skill covers the full docgen workflow, verified against an eval suite of 8 prompts:

- **Project scaffolding** — `doc/project.proj`, `doc/project.xml`, build scripts, and the matching `prepare/` configuration for one of three workflows: 100% manual, C# with auto-generation, or C++/Java with doxygen.
- **Authoring `.ds` content** — articles, namespace overviews, classes, members, BBCode markup, cross-references, examples, tables, lists.
- **Source comments** — guidance on writing C# XML doc comments, JavaDoc, and Doxygen comments so they extract cleanly through the matching pipeline.
- **Auto-generation pipeline** — wiring `Asm2Xml` (Mono.Cecil-based) for C#, and `doxygen → doxygen2ds` for C++/Java.
- **Merge mechanics** — the silent first-wins merge between hand-written and auto-generated content, including how to override individual auto-generated members by their CRC-suffixed keys.
- **Troubleshooting** — broken cross-references, shadowed content, stale `src/raw/` files, encoding issues.

Calibrated against docgen **0.1.34**. `Asm2Xml` Mode values supported: `net472`, `net50`, `net60`, `net70`, `net80`, `net90`, `net10.0` (note the dot only appears for .NET 10+).

## Installation

Copy `skills/docgen-skill/` into a Claude Code skills directory:

- **For one project:** `.claude/skills/docgen-skill/` at the repo root.
- **For your account globally:** `~/.claude/skills/docgen-skill/`.

Claude Code picks it up automatically. The skill triggers on mentions of docgen, `.ds` files, or the `doc/` directory of a repository that uses docgen — even when you don't say "docgen" explicitly.

## Layout

```
.
├── skills/
│   └── docgen-skill/                # the installable skill
│       ├── SKILL.md                 # workflow overview + when to read each reference
│       ├── references/
│       │   ├── project-files.md     # project.proj / project.xml / preparesettings.xml
│       │   ├── ds-format.md         # full .ds DSL reference (@tags + BBCode)
│       │   └── source-extraction.md # Asm2Xml (C#) + doxygen (C++/Java) pipelines
│       └── assets/
│           ├── manual-only/             # 100% hand-written scaffold
│           ├── csharp-single-stage/     # C# library + auto-gen scaffold
│           ├── doxygen-cpp-only/        # C++ + doxygen scaffold
│           ├── doxygen-java-only/       # Java + doxygen scaffold
│           └── doxygen-multilang/       # C++ + Java in one project
├── evals/
│   ├── evals.json                   # eval prompts used to test the skill
│   └── fixtures/                    # input files referenced by some eval prompts
├── LICENSE
└── README.md                        # this file
```

## Links

- **docgen** — https://github.com/gehtsoft-usa/docgen
- **docgen documentation** — https://docs.gehtsoftusa.com/docgen/

## Development

This repo is also the development workspace for the skill itself. The `evals/` directory holds eval prompts used to drive iteration: the prompts are run by parallel subagents simulating fresh Claude sessions, and outputs are graded against the rubric in `evals.json`. See `STATE.md` for the current iteration status.

Contributions, bug reports, and additional eval prompts are welcome.

## License

Apache 2.0 — see [LICENSE](LICENSE).
