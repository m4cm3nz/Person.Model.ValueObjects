# Changelog

All notable changes to this project are documented in this file. The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Fixed

- `default(Email)` converts to a `null` `string`, like the other value objects, instead of `""`. `EmailConverter` therefore throws `JsonException` for an uninitialized `Email` instead of writing `""`, which it could not read back. `ToString()`, `Local` and `Domain` still return an empty string. Use `Email?` for an optional address (#29).

## [10.0.2] - 2026-12-11

### Added

- `JsonSerializerOptions.UseLegacyJsonFormat()` (extension in `Person.Model.ValueObjects.Json`): opt in to writing `CPF`, `CNPJ`, `Mobile` and `LandLine` as the 8.0.0 JSON objects, for systems where a service that still runs 8.0.0 reads the JSON. The default write stays a string. In the phone objects, `Raw` is the canonical digits-only form.
- CI check of the public API against the published 8.0.0 package (`eng/check-api-compat.sh`, `Microsoft.DotNet.ApiCompat.Tool`). It is permanent: it keeps 8.0.0 clients safe while 10.x is supported. The only accepted difference is that `LandLineConverter` derives from `JsonConverter<LandLine>` (8.0.0: `JsonConverter<LandLine?>`), listed in `eng/ApiCompatSuppressions.xml`.
- `CEP` value object: Brazilian postal code (Correios), 8-digit numeric, mask `XXXXX-XXX`. Follows the same `readonly struct` + `[JsonConverter(typeof(CepConverter))]` pattern as all other types in the library.
- `PIS` value object: Brazilian worker identification number (also known as NIS / PASEP), 11-digit numeric with a weighted check digit (mod 11, weights `3,2,9,8,7,6,5,4,3,2`), mask `XXX.XXXXX.XX-X`.
- `Email` value object: email address validated against a practical subset of RFC 5321/5322. Normalized to lowercase on construction. Exposes `Local` and `Domain` properties.
- `CNH` value object: Brazilian driver's license number (Carteira Nacional de Habilitação), 11-digit numeric with two weighted check digits per the SENATRAN algorithm (Resolução CONTRAN nº 541/2015). No standard display mask — stored and serialized as plain digits.
- `LICENSE` file (MIT). The package already declared the MIT license expression; GitHub now detects it too.
- `.editorconfig` and `.github/dependabot.yml`, shared with the other `Infrastructure.Data.*` and `Person.Model.*` repositories. Dependabot checks NuGet packages and GitHub Actions every week.
- Package validation: `dotnet pack` compares the package with the published `10.0.1` and fails when the public API breaks.
- The package includes the XML documentation file.
- `CLAUDE.md`: a short guide for coding agents (project layout, build and test commands, breaking-change rules, conventions).

### Changed

- Package metadata: `NeutralLanguage` is `en` (the library has no resource files, so no runtime lookup changes), explicit `PackageId` and `Title`, and updated `Description` and `PackageTags`.
- `dotnet build` no longer creates a `.nupkg` (`GeneratePackageOnBuild` removed). The publish workflow runs `dotnet pack` explicitly.
- CI, publish and Pages workflows aligned with the shared workflow standard: `actions/checkout@v7.0.1`, `actions/setup-dotnet@v6.1.0`, .NET `10.0.x`.
- The publish workflow runs only on `v*.*.*` tags, fails when the tag does not match the csproj `<Version>`, runs the tests, and packs only the library to `./nupkg`.
- Documentation aligned with the standard shared by the `Infrastructure.Data.*` and `Person.Model.*` repositories. The README has NuGet version, downloads and license badges, a Quick start, the Compatibility and versioning and Migration sections, and only absolute links (nuget.org does not resolve relative links). `CONTRIBUTING.md` follows the common skeleton. The CHANGELOG uses only the Keep a Changelog section headings. The feature request and pull request templates are the shared copies.
- README: the samples that passed a value object to `Console.WriteLine` showed the display format, but that call uses the implicit `string` conversion and writes the raw value. The samples now call `ToString()`, and the README explains the difference. It also notes that `PIS`, `CNH`, `CEP` and `Email` are not in the published 10.0.1 package yet.
- Test project moved to NUnit 5 (`NUnit` 5.0.0, `NUnit3TestAdapter` 6.4.0, `NUnit.Analyzers` 4.15.0, `Microsoft.NET.Test.Sdk` 18.13.0, `coverlet.collector` 10.1.1), with Nullable enabled. Tests run in parallel with a new fixture instance per test (`AssemblyConfig.cs`); `ConventionTests` fails when either setting is removed. All 513 existing test cases are kept.
- Playground: `MudBlazor` 9.15.0, `Microsoft.AspNetCore.Components.WebAssembly` and `.DevServer` 10.0.16. Replaces Dependabot PRs #35-#38.

### Fixed

- Restored the 8.0.0 public API that 10.0.0 removed, so clients of 8.0.0 can update without code changes (#40). The members have the 8.0.0 signatures and behavior and are marked `[Obsolete]` (no removal version yet): `CPF` and `CNPJ` `IsOutOfRange`, `IsNumeric`, `IsElevenLength` / `IsFourteenLength`, `GetNumberFrom`, `GetCheckNumberFrom`; `LandLine.GetOnlyNumbersFrom`; `Mobile.GetOnlyNumbersFrom`; `Json.PhoneNumberFactory.Write`. The setters of `CPF.Number`, `CPF.CheckNumber` and `Mobile.CountryCode` are back too, with `[Obsolete]` on the setter only (reading the property does not warn). `CPF` and `Mobile` are no longer `readonly struct` because a `readonly struct` cannot have setters; `LandLine` stays `readonly`.
- The converters of `CPF`, `CNPJ`, `Mobile` and `LandLine` read the JSON that 8.0.0 wrote, next to the 10.x string: `{"Number":"..","CheckNumber":".."}` for `CPF` and `CNPJ`, and `{"Raw":"..","CountryCode":"..","AreaCode":"..","Number":".."}` for `Mobile` and `LandLine`. `PhoneNumberFactory.CreateMobile` and `CreateLandLine` read both shapes as well. Data written by 8.0.0 (database, cache, other services) no longer throws `JsonException`.
- The publish workflow referenced the `NUGET_API_KEY` secret, which no longer exists in the repository. The next tag would have failed at the push step.

### Security

- The publish workflow uses NuGet Trusted Publishing (`NuGet/login`, OIDC) instead of a long-lived API key.
- Every workflow has a read-only default `GITHUB_TOKEN` (`permissions: contents: read`). Extra permissions are granted only to the job that needs them (`id-token: write` for publish; `pages: write` and `id-token: write` for the Pages deploy).
- `actions/checkout` no longer persists credentials, and no `${{ }}` expression is used inside `run:` scripts.
- Actions are pinned by `.github/workflows/actions.lock` (generated by `gh actions-lock`). The new `Verify lockfile` workflow fails when the workflows and the lockfile disagree.
- Playground: `Microsoft.Extensions.Validation` 10.0.9 had a high severity vulnerability (GHSA-rqwp-67g9-2w53, NU1903). `Microsoft.AspNetCore.Components.WebAssembly` 10.0.16 brings in the patched 10.0.16.

---

## [10.0.1] - 2026-06-10

### Fixed

- Re-published with correct package contents. The `10.0.0` NuGet package was built from an earlier state and was missing `CpfConverter`, `CnpjConverter`, and the `[JsonConverter]` attributes on all five value object structs.

---

## [10.0.0] - 2026-06-09

### Breaking changes

#### All value objects
- `[Serializable]` attribute removed. Code relying on `BinaryFormatter` or runtime serialization must be updated.

#### CNPJ
- Lowercase letters now throw `ArgumentOutOfRangeException` instead of being silently normalized.
- `ToString()` uses substring-based formatting for all formats, including alphanumeric (`AB.123.456/0001-10`).
- `IsNumeric(string)`, `IsFourteenLength(string)`, and `IsOutOfRange(string)` removed from the public API.
- `GetNumberFrom(string)` and `GetCheckNumberFrom(string)` removed from the public API — use the `Number` and `CheckNumber` instance properties instead.

#### CPF
- `IsNumeric(string)`, `IsElevenLength(string)`, and `IsOutOfRange(string)` removed from the public API.
- `GetNumberFrom(string)` and `GetCheckNumberFrom(string)` removed from the public API — use the `Number` and `CheckNumber` instance properties instead.

#### LandLine / Mobile
- `Raw` now always returns the canonical form `CountryCode + AreaCode + Number`, regardless of the input format. Code that relied on `Raw` returning the exact digits of the original input needs to be updated.
- `GetOnlyNumbersFrom(string)` removed from the public API — digit extraction is now internal.
- `ToString()` format corrected: now returns `+55 (51) 3635-2520` (area code in parentheses, hyphen in local number). The previous format was `+55 (51 3635 2520)`.

#### JSON converters
- `LandLineConverter` and `MobileConverter` previously serialized a JSON object (`{"Raw":"...","CountryCode":"...","AreaCode":"...","Number":"..."}`). They now serialize as a plain JSON string (the canonical `Raw` value), consistent with `CardNumberConverter`. Existing payloads produced with the old converters are **not** compatible with this version.
- `LandLineConverter` changed from `JsonConverter<LandLine?>` to `JsonConverter<LandLine>`. Property-level `[JsonConverter(typeof(LandLineConverter))]` annotations remain valid but are no longer required.

#### CardNumber
- `Number` property removed from the public API — the raw PAN is accessible via the implicit `string` cast (`(string)card`). This prevents accidental exposure in logs, default serialization, and reflection-based tooling.

### Added

#### JSON converters — all five value objects
- `CpfConverter` and `CnpjConverter` added to the `Person.Model.ValueObjects.Json` namespace.
- All five value objects (`CPF`, `CNPJ`, `Mobile`, `LandLine`, `CardNumber`) now carry a `[JsonConverter]` attribute on the struct itself. `System.Text.Json` discovers the correct converter automatically — no `[JsonConverter]` annotation on properties and no `options.Converters.Add()` call is needed.
- Null handling: JSON `null` for a nullable property (`T?`) returns `null`; JSON `null` for a non-nullable property throws `JsonException`; non-string tokens (numbers, booleans, objects) throw `JsonException`.

```csharp
public class Subscriber
{
    public CPF       Cpf      { get; set; }
    public CNPJ?     Cnpj     { get; set; }
    public Mobile    Mobile   { get; set; }
    public LandLine? LandLine { get; set; }
}

var json   = JsonSerializer.Serialize(subscriber);            // works out of the box
var result = JsonSerializer.Deserialize<Subscriber>(json);    // works out of the box
```

#### CNPJ — alphanumeric format
Support for the new alphanumeric CNPJ format from Receita Federal (IN RFB nº 2.229/2024), effective July 2026.

- Format: `[A-Z0-9]{12}[0-9]{2}` — the last two characters (check digits) remain always numeric.
- The validation algorithm uses ASCII-48 mapping as per the official specification.
- `ToString()`, `IsValid()`, and `StripMask()` work for both formats.

```csharp
CNPJ cnpj = "AB123456000110";
Console.WriteLine(cnpj.ToString());  // AB.123.456/0001-10
CNPJ.IsValid("AB123456000110");      // true
```

### Changed

#### Platform
- Migrated from .NET 8 to .NET 10.

#### CNPJ / CPF
- `IEquatable<T>`, `operator ==`, `operator !=`, and `GetHashCode` implemented explicitly, eliminating the reflection cost of `ValueType` in collections.
- `InvalidOperationException` messages (null assignment via implicit operator) corrected to guide the use of `CNPJ?` / `CPF?`.

#### LandLine / Mobile
- Declared as `readonly struct`, aligned with `CNPJ`, `CPF`, and `CardNumber`.
- Equality fixed: two logically equivalent numbers created from inputs in different formats (e.g., `"5136352520"` and `"+55 (51) 3635-2520"`) are now equal.
- Regex fixed: separator `[-| ]` replaced by `[- ]` (the pipe character is not a valid separator in phone numbers).

#### CardNumber
- `IsValid` now validates length (13–19 digits) and rejects non-numeric characters by returning `false`, instead of throwing `FormatException`.
- `ToString()` formats into groups of 4 digits based on the actual number length, without zero-padding (previous behavior produced incorrect results for Diners/AmEx cards).
- Public property `Number` exposed.
- `IEquatable<CardNumber>`, `operator ==`, and `operator !=` implemented.
- `implicit operator string` parameter renamed from `goodThruDate` to `cardNumber`.

#### Documentation

- XML docs added to `CPF`, `LandLine`, `Mobile`, and `CardNumber`; translated to English across all value objects.
- README updated: `CardNumber` and `JSON converters` sections added; corrected examples and references to removed methods; updated regex patterns.

#### Performance

- **All validation algorithms**: `Enumerable.Distinct().Count() == 1` replaced with a zero-allocation char loop; `int[]` heap allocations in CNPJ/CPF check-digit routines replaced with `stackalloc Span<int>` — eliminates 3–5 heap allocations per `IsValid` call.
- **CPF check-digit**: LINQ closure (`values.Sum(v => v * weight--)`) replaced with an explicit loop, eliminating delegate allocation per call.
- **StripMask (CNPJ/CPF)**: four chained `string.Replace` calls replaced with a single-pass `stackalloc` char filter — reduces peak allocations from 4 to 1 per call.
- **Phone number construction (LandLine/Mobile)**: `ExtractDigits` rewritten using `stackalloc` char filter instead of `MatchCollection` + `string.Join` — reduces allocations from ~12 to 1 per digit extraction.
- **Source-generated regexes**: all five compiled regexes migrated to `[GeneratedRegex]`, eliminating runtime IL emission (`DynamicMethod`) and making the library AOT-compatible. Phone patterns use `RegexOptions.NonBacktracking` for provably O(n) matching.

### Fixed

- **CardNumber.IsValid**: now returns `false` for `null` input (consistent with `CNPJ.IsValid` and `CPF.IsValid`), replacing the previous `NullReferenceException`.
- **LandLine / Mobile**: inconsistent equality between instances of the same number in different input formats (see `Raw` breaking change above).
- **All value objects**: `\d` in regex patterns replaced with `[0-9]` — `\d` in .NET matches any Unicode decimal digit (Arabic-Indic, Devanagari, etc.), not just ASCII digits. This prevented nonsense input from being correctly rejected.
- **All value objects**: `default(T).ToString()` now returns `string.Empty` instead of throwing `NullReferenceException`. The default struct state (uninitialized) is a known C# limitation; the null guard makes it safe for use in collections and nullable contexts.

### Security

- **DoS via large payloads**: constructors and `IsValid` methods now reject inputs exceeding a safe maximum length before performing any string manipulation. Prevents multi-megabyte payloads from triggering multi-allocation `StripMask` chains.
- **CardNumber.ToString() masked by default**: `ToString()` now returns a masked representation (e.g. `**** **** **** 4286`) to prevent accidental PAN exposure in logs and structured output. Use `ToFormatted()` for the full formatted number.
- **JSON converters**: `CardNumberConverter` and `MobileConverter` now handle `JsonTokenType.Null` explicitly instead of passing `null!` to constructors.
