# GitHub Copilot Instructions

This repository contains documentation and sample applications
for the LeafletForBlazor NuGet package.

## Shared instructions

Read and follow the repository-level `AGENTS.md` file.

`AGENTS.md` defines:
- Repository structure and purpose
- LeafletForBlazor v4 API conventions
- Sample application development rules
- Build and validation procedures
- Deprecated APIs and restrictions

## Copilot-specific guidelines

- Prefer existing working samples under `WASM/`.
- Preserve the exact LeafletForBlazor API syntax.
- Do not invent methods, properties, or overloads.
- Do not use obsolete APIs from `OLD/`.
- Generate code compatible with the target framework.
- When modifying samples, preserve their existing NuGet version.
- Verify generated code through compilation when possible.

If instructions conflict, follow the repository-specific
rules in `AGENTS.md`.