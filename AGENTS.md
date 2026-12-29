# AGENTS.md

## What this repository is
Documentation and **sample applications** for the NuGet package
[LeafletForBlazor](https://www.nuget.org/packages/LeafletForBlazor) — a Blazor `Map`
component wrapping Leaflet.js, written so users work in pure C# (no JS/CSS setup).

The package **source code is NOT in this repo**. Samples reference the published
NuGet package. Do not try to modify library internals here.

## Repository layout
- `WASM/` — **current (v4) samples**, Blazor WebAssembly Standalone, .NET 9. Primary reference.
  - `Basic/` — LoadParameters, Attribution, Basemaps, MapLoadEvent, View
  - `StreamPoint/` — Add, Remove, Update, OnClickEvent, Appearance (charts, SVG)
  - `Files/` — GeoJSON from files, styles, tooltips, template literals, events
  - `Objects/` — RFC 7946 objects loaded from C#
  - `Media/` — ImageBuilder, VideoBuilder
  - `Components/` — Legend, MapPopup, Toolbar, Toggle (MapComponents slot)
  - `Plugins/` — MapPlugins slot (Hello Plugin, Leaflet.Fullscreen, Leaflet.Geodesic)
  - `Dashboard/`, `Performance/` — real-time / fleet scenarios
- `MAUI Blazor/` — same features for .NET MAUI Blazor Hybrid.
- `docs/` — images, gifs, diagrams used by READMEs and API_REFERENCE.md.
- `OLD/` — **obsolete API (RealTimeMap, pre-v4, net7.0). Never use as reference.
  Never copy code from here into new samples or answers.**
- `Fundamentals.md` — core concepts (Fluent API, LINQ destructuring, rehydration).

Each sample folder has its own `README.md`; the root README links to them.

## Build / run
```bash
dotnet build "WASM/Basic/LoadParameters/LoadParameters"
dotnet run --project "WASM/Basic/LoadParameters/LoadParameters"
```
Paths contain spaces — always quote them. There is no test project.

## API conventions (v4)
- Setup: `@using LeafletForBlazor`, `@using static LeafletForBlazor.Map`,
  `@using static LeafletForBlazor.techs.maps.Leaflet` in `_Imports.razor`.
- Map interaction happens after load, in `OnAfterMapLoaded(MapEventArgs args)`;
  get the map with `var map = args.sender as Map;`.
- Entry points on `Map`: `View`, `Attribution`, `Geometric.Points`,
  `Geometric.From.Files`, `Geometric.From.Objects`, `Media`.
- Property names on data classes are lowercase (`location`, `zoomLevel`,
  `coordinates`, `guid`, `type`) — preserve this casing.
- LeafletForBlazor API coordinates generally use latitude, longitude. GeoJSON coordinates follow RFC 7946: longitude, latitude. Never interchange these conventions..
- Use asynchronous API methods when available and appropriate. Always await methods returning Task or ValueTask unless intentionally implementing fire-and-forget behavior..

## Rules for new samples
1. Target `net9.0`, Blazor WebAssembly Standalone (or MAUI under `MAUI Blazor/`).
2. Preserve the existing NuGet package version when modifying samples. For new samples, use the latest stable version compatible with the target framework..
3. One feature per sample; folder name = feature name.
4. Add a `README.md` with: purpose, Razor snippet, C# snippet, screenshot in `docs/images/`.
5. Link the new README from the root `README.md` in the relevant section.
6. Code in README snippets must compile — copy it from the working sample.
7. After modifying a sample, run dotnet build for the affected project. Do not claim compilation success unless the build actually succeeds. If compilation cannot be performed, explicitly report that limitation.

## Do not
- Do not edit or reference `OLD/`.
- Do not commit `bin/`, `obj/`, `.vs/`.
- Do not invent API members; if unsure, search existing `WASM/` samples first.

## Documentation and API verification

When generating or modifying LeafletForBlazor code:

1. Use current v4 samples under `WASM/` as the primary reference.
2. Consult the README.md associated with the relevant feature.
3. Use `Fundamentals.md` for architectural concepts.
4. Never infer API members solely from naming conventions.
5. Preserve exact method names, parameter types, and casing.
6. Verify generated code against the installed NuGet package.
7. Build modified projects before reporting success.
8. Never use obsolete APIs from `OLD/`.
9. For GeoJSON, follow RFC 7946 coordinate ordering:
   longitude, latitude.
10. Report any uncertainty or documentation inconsistency.