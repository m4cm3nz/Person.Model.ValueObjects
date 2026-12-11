# Contributing

Thank you for your interest in contributing to **Person.Model.ValueObjects**.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Any editor — Visual Studio, Rider, or VS Code with the C# extension

The tests need no emulator or external service.

## Setting up

```bash
git clone https://github.com/m4cm3nz/Person.Model.ValueObjects.git
cd Person.Model.ValueObjects
dotnet restore
dotnet build
dotnet test
```

To try your change in the browser, run the Blazor WebAssembly playground
(`dotnet run --project Person.Model.ValueObjects.Playground`) and open `http://localhost:5008`.

## How to contribute

### Reporting a bug

Open an issue using the **Bug report** template. Include a minimal reproduction snippet.

### Proposing a feature

Open an issue **before writing any code**, so the design can be discussed first:

- To change an existing value object, use the **Feature request** template.
- To add a new value object, use the **Value object proposal** template. A proposal needs a citable official
  specification (Receita Federal, ANATEL, Correios, DENATRAN, etc.) and a defined validation algorithm.
  Proposals without a spec will be closed.

### Submitting a pull request

1. Fork the repository and create a branch from `master`.
2. Make your changes following the conventions below.
3. Run `dotnet build` and `dotnet test` — both must pass with zero warnings.
4. Add an entry to `CHANGELOG.md` under `[Unreleased]`.
5. Open a PR against `master` using the provided template. Link the issue with `Closes #N`.

PRs that add a value object without a linked approved proposal may be closed without review.

If you change a `uses:` line in `.github/workflows/`, regenerate `.github/workflows/actions.lock` with
`gh actions-lock` and check it with `gh actions-lock --verify`.

---

## Conventions

### Value object anatomy

Every value object in this library follows the same pattern:

```csharp
[JsonConverter(typeof(XxxConverter))]
public readonly struct Xxx : IEquatable<Xxx>
{
    // private const MaxInputLength — reject longer input before any string work
    // private backing field(s)
    // public properties (no setter)
    // constructor — validates and assigns
    // override ToString()
    // implicit operator string (cast to raw value)
    // implicit operator Xxx(string) — throws InvalidOperationException for null
    // implicit operator Xxx?(string) — returns null for null
    // IEquatable<Xxx>, operator ==, operator !=, GetHashCode
    // static IsValid(string?) — never throws, returns bool
    // static StripMask(string) — if the type has a display mask
}
```

And a matching converter in `Person.Model.ValueObjects.Json`:

```csharp
public class XxxConverter : JsonConverter<Xxx>
{
    public override bool HandleNull => true;

    public override Xxx Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Null)
            throw new JsonException("Xxx cannot be null. Use Xxx? for nullable.");
        if (reader.TokenType != JsonTokenType.String)
            throw new JsonException($"Expected a JSON string for Xxx, got {reader.TokenType}.");
        return new(reader.GetString()!);
    }

    public override void Write(Utf8JsonWriter writer, Xxx value, JsonSerializerOptions options)
    {
        var raw = (string)value;
        if (raw is null)
            throw new JsonException("Cannot serialize a default (uninitialized) Xxx.");
        writer.WriteStringValue(raw);
    }
}
```

A new value object also needs a section in `README.md` and an entry in the playground's `DemoCatalog`.

### Testing

- Use NUnit (project `Person.Model.ValueObjectsTests`). Follow the naming pattern in existing test files.
- Every public behavior must have at least one test.
- Tests must cover: valid input, invalid input (wrong format, wrong check digit, null), `IsValid`, `StripMask`,
  `ToString`, equality, and JSON round-trip.

### Commit messages

Use the [Conventional Commits](https://www.conventionalcommits.org/) format, in English:

```
feat: add CEP value object
fix: correct LandLine area code extraction for inputs without DDI
docs: update README with CEP examples
chore: bump version to 10.1.0
perf: replace LINQ in CPF check-digit with explicit loop
```

Put the issue number in the PR title, for example `feat: add CNH value object (#13)`.

### Breaking changes

- Patch and minor versions never break the public API or change behavior.
- A breaking change ships only in a major version. List it under `### Breaking changes` in `CHANGELOG.md` and
  add migration notes.
- Mark a member `[Obsolete]` for at least one minor version before you remove it.
- `dotnet pack` runs package validation against the last published version of the same major and fails when the
  public API breaks.

### Comments

Write no comments unless the *why* is non-obvious — a hidden constraint, a regulatory edge case, or a workaround for a specific bug. Do not describe what the code does.

---

## Branch and release model

- `master` is the stable branch. Changes reach it only through pull requests, merged with a merge commit.
- Versions follow [Semantic Versioning](https://semver.org). The major version follows the .NET version
  (10.x → net10.0).
- Pushing a `vX.Y.Z` tag publishes the package to NuGet through `.github/workflows/publish.yml`, with NuGet
  Trusted Publishing. The tag must match `<Version>` in the library csproj.
- The playground is deployed to GitHub Pages by `.github/workflows/pages.yml` on every push to `master` that
  changes the playground, the library or that workflow.
