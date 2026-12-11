# CLAUDE.md

Guidance for coding agents that work in this repository. Write everything in English: code, comments, commit
messages, branches, pull requests and documentation.

## What this is

`Person.Model.ValueObjects` is a NuGet package (target `net10.0`) with value objects for Brazilian person and
company data: `CPF`, `CNPJ`, `PIS`, `CNH`, `CEP`, `LandLine`, `Mobile`, `Email` and `CardNumber`. Each type is a
`readonly struct` that validates on construction, converts implicitly from and to `string`, formats for display
in `ToString()`, and serializes with `System.Text.Json` through a converter that the type's `[JsonConverter]`
attribute selects.

## Project layout

| Path | Content |
|---|---|
| `Person.Model.ValueObjects/` | The library (the only packed project). One file per value object, `Patterns.cs` (source-generated regexes), `PhoneNumber.cs` (`IPhoneNumber`). |
| `Person.Model.ValueObjects/Json/` | One `JsonConverter<T>` per value object. |
| `Person.Model.ValueObjectsTests/` | NUnit tests, one file per value object plus `JsonConvertersTests.cs`. |
| `Person.Model.ValueObjects.Playground/` | Blazor WebAssembly demo that references the library project. `DemoCatalog.cs` lists the value objects it shows. Deployed to GitHub Pages. |
| `Person.Model.ValueObjects.sln` | The solution with the three projects. |
| `.github/workflows/` | `ci.yml`, `publish.yml`, `pages.yml`, `verify-lockfile.yml` and `actions.lock`. |

## Build and test

```bash
dotnet build      # must finish with 0 warnings
dotnet test       # NUnit; no emulator or external service
dotnet pack Person.Model.ValueObjects/Person.Model.ValueObjects.csproj -c Release   # runs package validation
dotnet run --project Person.Model.ValueObjects.Playground                        # playground on http://localhost:5008
```

- `dotnet build` does not create a package. Package validation runs only in `dotnet pack`.
- The library has `<Nullable>enable</Nullable>` and `GenerateDocumentationFile`. `CS1591` (missing XML docs) is
  suppressed in the csproj until the missing docs are written.

## Public API and breaking changes

The major version follows the .NET version (8.x → net8.0, 10.x → net10.0). Minor and patch versions follow
Semantic Versioning: they never break the public API. Breaking changes only ship in a major version, are listed
under "Breaking changes" in the CHANGELOG, and come with migration notes. Members are marked
`[Obsolete]` for at least one minor version before they are removed.

- Package validation (`EnablePackageValidation` with `PackageValidationBaselineVersion` = the last published
  version of the same major) makes `dotnet pack` fail when the public API breaks. Do not change the baseline to
  hide a break.
- A behavior change is also a breaking change (for example a different `ToString()` format, a different
  exception type, or a different JSON wire format).
- Keep the README samples in step with the public API. The README is also the package README on nuget.org,
  so every link in it must be absolute.

## Conventions

- Follow the value object anatomy and the converter template in `CONTRIBUTING.md`.
- Every public behavior has a test (valid input, invalid input, `IsValid`, `StripMask`, `ToString`, equality,
  JSON round-trip).
- Commits use Conventional Commits (`feat:`, `fix:`, `docs:`, `chore:`, `test:`, `ci:`, `perf:`). One change per
  pull request, with the issue number in the PR title, for example `feat: add CNH value object (#13)`.
- Update `CHANGELOG.md` under `[Unreleased]` in the same pull request (Keep a Changelog headings only:
  Breaking changes, Added, Changed, Deprecated, Removed, Fixed, Security).
- Branch from `master` and open a pull request. Do not commit to `master` directly.

## Workflows

- `ci.yml` builds and tests on pushes and pull requests to `master` (job `build-and-test`).
- `publish.yml` runs on a `vX.Y.Z` tag. It checks that the tag matches `<Version>` in the library csproj, runs
  the tests, packs only the library and pushes it with NuGet Trusted Publishing (no API key).
- `pages.yml` deploys the playground to GitHub Pages.
- `verify-lockfile.yml` checks `.github/workflows/actions.lock`.
- After any change to `uses:` in `.github/workflows`, regenerate `actions.lock` with `gh actions-lock` and run
  `gh actions-lock --verify`.
