# Claude Code Instructions

This repository uses shared AI agent instructions.

## Required instructions

Read and follow `AGENTS.md` before making changes
or generating code based on this repository.

`AGENTS.md` is the authoritative source for:
- Repository structure and purpose
- LeafletForBlazor v4 API conventions
- Sample application development rules
- Build and validation procedures
- Restrictions and deprecated APIs

## Claude-specific behavior

- Consult the relevant WASM sample before generating code.
- Do not assume undocumented API members exist.
- When uncertain, inspect working examples.
- Report compilation failures and unresolved API questions.

## Instruction precedence

Follow `AGENTS.md` for all repository-specific rules.
Claude-specific instructions supplement those rules
and must not contradict them.