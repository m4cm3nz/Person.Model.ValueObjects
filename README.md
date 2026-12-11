# Person.Model.ValueObjects

[![CI](https://github.com/m4cm3nz/Person.Model.ValueObjects/actions/workflows/ci.yml/badge.svg)](https://github.com/m4cm3nz/Person.Model.ValueObjects/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/Person.Model.ValueObjects)](https://www.nuget.org/packages/Person.Model.ValueObjects)
[![NuGet downloads](https://img.shields.io/nuget/dt/Person.Model.ValueObjects)](https://www.nuget.org/packages/Person.Model.ValueObjects)
[![License](https://img.shields.io/github/license/m4cm3nz/Person.Model.ValueObjects)](https://github.com/m4cm3nz/Person.Model.ValueObjects/blob/master/LICENSE)
[![Live demo](https://img.shields.io/badge/demo-playground-594ae2)](https://m4cm3nz.github.io/Person.Model.ValueObjects/)
[![Buy me a coffee](https://img.shields.io/badge/buy%20me%20a%20coffee-support-ffdd00?logo=buymeacoffee&logoColor=000)](https://buymeacoffee.com/rmcmenzc)

Value objects for Brazilian person and company data (CPF, CNPJ, PIS, CNH, CEP, landline and mobile phone
numbers, email address and payment card number), for .NET applications that model these values as types
instead of strings. Each type validates on construction, formats for display and serializes with
`System.Text.Json`. Targets `net10.0`.

## Installation

```bash
dotnet add package Person.Model.ValueObjects
```

## Quick start

```csharp
using Person.Model.ValueObjects;

var company = new Company
{
    Cnpj  = "39.612.247/0001-02", // validated on assignment; the mask is optional
    Phone = "(51) 3635-0020"
};

Console.WriteLine(company.Cnpj.ToString());  // 39.612.247/0001-02
Console.WriteLine((string)company.Cnpj);     // 39612247000102
Console.WriteLine(company.Cnpj.CheckNumber); // 02
Console.WriteLine(company.Phone.ToString()); // +55 (51) 3635-0020
Console.WriteLine(company.Phone.AreaCode);   // 51

Console.WriteLine(CNPJ.IsValid("39.612.247/0001-03")); // False (wrong check digits)

public class Company
{
    public CNPJ     Cnpj  { get; set; }
    public LandLine Phone { get; set; }
}
```

Invalid input throws: `company.Cnpj = "39.612.247/0001-03"` throws `InvalidCastException` (wrong check digits).

---

## Why value objects?

Instead of passing a `CPF` around as a `string`, you model it as a type that
*cannot exist in an invalid state*: validation happens once, in the constructor, and every method that
accepts a `CPF` is guaranteed a valid one. You get rid of primitive obsession, scattered `if`-validation,
and whole classes of bugs (a CEP assigned to a phone field simply won't compile).

**The tradeoff:** a few more types and a little ceremony at the boundaries (parsing input, serializing
output). This package absorbs most of that cost for you — implicit string conversions and JSON converters
are built in.

## Value objects

All types are in the `Person.Model.ValueObjects` namespace. The JSON converters are in
`Person.Model.ValueObjects.Json`.

| Type | What it models | Check digits | `ToString()` |
|---|---|---|---|
| `CPF` | *Cadastro de Pessoa Física* (individual) | 2 (mod 11) | `991.944.150-30` |
| `CNPJ` | *Cadastro Nacional de Pessoa Jurídica* (company), numeric and alphanumeric | 2 (mod 11) | `39.612.247/0001-02` |
| `PIS` | *Programa de Integração Social* (worker), also NIS / PASEP | 1 (mod 11) | `123.45678.91-9` |
| `CNH` | *Carteira Nacional de Habilitação* (driver's license) | 2 (SENATRAN) | `84718735264` (no mask) |
| `CEP` | *Código de Endereçamento Postal* (postal code) | none | `01310-100` |
| `LandLine` | Landline phone number | none | `+55 (51) 3635-2520` |
| `Mobile` | Mobile phone number | none | `+55 (51) 93635-1064` |
| `Email` | Email address | none | `user@example.com` (lowercase) |
| `CardNumber` | Payment card number | Luhn (mod 10) | `**** **** **** 4286` (masked) |

> `PIS`, `CNH`, `CEP` and `Email` are on `master` and listed under `[Unreleased]` in the
> [CHANGELOG](https://github.com/m4cm3nz/Person.Model.ValueObjects/blob/master/CHANGELOG.md).
> The latest published package (10.0.1) does not contain them yet.

### Common behavior

- Every type is a `readonly struct` with `IEquatable<T>` and the `==` and `!=` operators. Two values are equal when
  their raw values are equal (for example, `LandLine` values built from `"5136352520"` and
  `"+55 (51) 3635-2520"` are equal).
- **From `string`:** the constructor and the implicit conversion validate the input and throw when it is
  invalid. A `null` string converted to `T` throws `InvalidOperationException` (`ArgumentNullException` for
  `CardNumber`). Use `T?` for an optional value. `CPF`, `CNPJ`, `PIS`, `CNH`, `CEP` and `Email` also convert a
  `null` string to a `null` `T?`. For `LandLine`, `Mobile` and `CardNumber`, assign the `null` literal instead:
  a `null` string throws.
- **To `string`:** the implicit conversion returns the raw value, without a mask. `ToString()` returns the
  display format. A method that takes a `string` parameter, such as `Console.WriteLine(value)`, uses the
  implicit conversion, so it gets the raw value. Call `ToString()` or use string interpolation (`$"{value}"`)
  to get the display format.
- `default(T).ToString()` returns `string.Empty`.

---

## CPF

*Cadastro de Pessoa Física* — Brazilian Social Security Number.

11 numeric digits: a 9-digit root and 2 check digits (mod 11). Dots, hyphens and leading or trailing white
space are stripped on construction. Inputs longer than 20 characters are rejected.

### Creation

```csharp
var cpf = new CPF("99194415030");
var cpf = new CPF("991.944.150-30"); // mask accepted

CPF cpf = "99194415030";  // implicit operator
CPF? cpf = null;          // nullable
```

| Exception | Condition |
|---|---|
| `ArgumentNullException` | `null` passed to constructor |
| `InvalidOperationException` | `null` assigned via implicit operator — use `CPF?` |
| `ArgumentOutOfRangeException` | non-numeric, wrong length, or input longer than 20 characters |
| `InvalidCastException` | check digits do not match |

### Properties

```csharp
CPF cpf = "99194415030";

Console.WriteLine((string)cpf);     // 99194415030
Console.WriteLine(cpf.Number);      // 991944150
Console.WriteLine(cpf.CheckNumber); // 30
Console.WriteLine(cpf.ToString());  // 991.944.150-30
```

### Static helpers

```csharp
CPF.IsValid("99194415030");       // true
CPF.IsValid("991.944.150-30");    // true  (mask accepted)
CPF.IsValid("23412412412");       // false (wrong check digit)
CPF.IsValid(null);                // false

CPF.StripMask("991.944.150-30"); // 99194415030
```

---

## CNPJ

*Cadastro Nacional de Pessoa Jurídica* — Brazilian Employer Identification Number.

Supports both the legacy numeric format and the **new alphanumeric format** introduced by
[IN RFB nº 2.229/2024](https://www.gov.br/receitafederal/pt-br/centrais-de-conteudo/publicacoes/perguntas-e-respostas/cnpj/cnpj-alfanumerico.pdf),
effective July 2026.

**Format:** `[A-Z0-9]{12}[0-9]{2}` — the last two characters (check digits) are always numeric.
Formatting characters (`.` `/` `-`) and leading or trailing white space are stripped on construction.
Lowercase letters are **rejected** — the caller is responsible for casing. Inputs longer than 25 characters
are rejected.

### Creation

```csharp
// constructor — with or without mask
var cnpj = new CNPJ("39612247000102");
var cnpj = new CNPJ("39.612.247/0001-02");

// implicit operator
CNPJ cnpj = "39612247000102";

// nullable
CNPJ? cnpj = null;

// alphanumeric (effective July 2026)
var cnpj = new CNPJ("AB123456000110");
```

| Exception | Condition |
|---|---|
| `ArgumentNullException` | `null` passed to constructor |
| `InvalidOperationException` | `null` assigned via implicit operator — use `CNPJ?` |
| `ArgumentOutOfRangeException` | wrong length, invalid characters, lowercase letters, or input longer than 25 characters |
| `InvalidCastException` | check digits do not match |

### Properties

```csharp
CNPJ cnpj = "39612247000102";

Console.WriteLine((string)cnpj);     // 39612247000102
Console.WriteLine(cnpj.Number);      // 396122470001
Console.WriteLine(cnpj.CheckNumber); // 02
Console.WriteLine(cnpj.ToString());  // 39.612.247/0001-02
```

Alphanumeric:

```csharp
CNPJ cnpj = "AB123456000110";

Console.WriteLine((string)cnpj);     // AB123456000110
Console.WriteLine(cnpj.Number);      // AB1234560001
Console.WriteLine(cnpj.CheckNumber); // 10
Console.WriteLine(cnpj.ToString());  // AB.123.456/0001-10
```

### Static helpers

```csharp
CNPJ.IsValid("39612247000102");     // true
CNPJ.IsValid("39.612.247/0001-02"); // true  (mask accepted)
CNPJ.IsValid("AB123456000110");     // true  (alphanumeric)
CNPJ.IsValid("39612237000102");     // false (wrong check digit)
CNPJ.IsValid(null);                 // false

CNPJ.StripMask("39.612.247/0001-02"); // 39612247000102
CNPJ.StripMask("AB.123.456/0001-10"); // AB123456000110
```

---

## PIS

*Programa de Integração Social* — Brazilian worker identification number, also known as NIS (*Número de Identificação Social*) or PASEP (*Patrimônio do Servidor Público*). Issued by Caixa Econômica Federal / DATAPREV.

11 numeric digits with a weighted check digit (mod 11, weights `3,2,9,8,7,6,5,4,3,2`).
Display mask: `XXX.XXXXX.XX-X`. Dots, hyphens and leading or trailing white space are stripped on
construction. Inputs longer than 20 characters are rejected.

### Creation

```csharp
var pis = new PIS("12345678919");
var pis = new PIS("123.45678.91-9"); // mask accepted

PIS pis = "12345678919";  // implicit operator
PIS? pis = null;          // nullable
```

| Exception | Condition |
|---|---|
| `ArgumentNullException` | `null` passed to constructor |
| `InvalidOperationException` | `null` assigned via implicit operator — use `PIS?` |
| `ArgumentOutOfRangeException` | non-numeric, wrong length, or input longer than 20 characters |
| `InvalidCastException` | check digit does not match |

### Properties

```csharp
PIS pis = "12345678919";

Console.WriteLine((string)pis);    // 12345678919
Console.WriteLine(pis.ToString()); // 123.45678.91-9
```

### Static helpers

```csharp
PIS.IsValid("12345678919");      // true
PIS.IsValid("123.45678.91-9");   // true  (mask accepted)
PIS.IsValid("12345678910");      // false (wrong check digit)
PIS.IsValid(null);               // false

PIS.StripMask("123.45678.91-9"); // 12345678919
```

---

## CNH

*Carteira Nacional de Habilitação* — Brazilian driver's license number issued by SENATRAN/DETRAN.

11 numeric digits with two weighted check digits per the SENATRAN algorithm
(Resolução CONTRAN nº 541/2015). No standard display mask — the number is stored and
displayed as a plain 11-digit string. Leading and trailing white space is stripped automatically.
Inputs longer than 20 characters are rejected.

### Creation

```csharp
var cnh = new CNH("84718735264");

CNH cnh = "84718735264";  // implicit operator
CNH? cnh = null;          // nullable
```

| Exception | Condition |
|---|---|
| `ArgumentNullException` | `null` passed to constructor |
| `InvalidOperationException` | `null` assigned via implicit operator — use `CNH?` |
| `ArgumentOutOfRangeException` | non-numeric, wrong length, or input longer than 20 characters |
| `InvalidCastException` | check digits do not match |

### Properties

```csharp
CNH cnh = "84718735264";

Console.WriteLine((string)cnh);    // 84718735264
Console.WriteLine(cnh.ToString()); // 84718735264
```

### Static helpers

```csharp
CNH.IsValid("84718735264"); // true
CNH.IsValid("84718735261"); // false (wrong check digit)
CNH.IsValid(null);          // false

CNH.StripMask("  84718735264  "); // 84718735264
```

---

## CEP

Brazilian postal code (*Código de Endereçamento Postal*) defined by Correios.
8 numeric digits, optionally formatted as `XXXXX-XXX`. No check digit — structural validation only.
The hyphen and leading or trailing white space are stripped on construction. Inputs longer than
20 characters are rejected.

### Creation

```csharp
var cep = new CEP("01310100");
var cep = new CEP("01310-100"); // mask accepted

CEP cep = "01310100";  // implicit operator
CEP? cep = null;       // nullable
```

| Exception | Condition |
|---|---|
| `ArgumentNullException` | `null` passed to constructor |
| `InvalidOperationException` | `null` assigned via implicit operator — use `CEP?` |
| `ArgumentOutOfRangeException` | non-numeric, wrong length, or input longer than 20 characters |

### Properties

```csharp
CEP cep = "01310100";

Console.WriteLine((string)cep);     // 01310100
Console.WriteLine(cep.ToString());  // 01310-100
```

### Static helpers

```csharp
CEP.IsValid("01310100");    // true
CEP.IsValid("01310-100");   // true  (mask accepted)
CEP.IsValid("0131010");     // false (too short)
CEP.IsValid(null);          // false

CEP.StripMask("01310-100"); // 01310100
```

---

## LandLine

Brazilian landline phone number in ANATEL standard format.
First digit of the local number must be between 2 and 5.

Accepted patterns (DDI `55` optional, DDD required, punctuation and spaces flexible):

```
^(\+?55 ?)? ?(\([1-9]{2}\)|[1-9]{2}) ?([2-5][0-9]{3}[- ]?[0-9]{4})$
```

`LandLine` implements `IPhoneNumber` (`Raw`, `CountryCode`, `AreaCode`, `Number`). It has no static
`IsValid` or `StripMask` helper. Inputs longer than 30 characters are rejected.

### Creation

```csharp
var landLine = new LandLine("5136352520");

// multiple input formats accepted
LandLine landLine = "+55(51)3635-2520";
LandLine landLine = "+55 (51) 3635-2520";
LandLine landLine = "51 3635 2520";

LandLine? landLine = null; // nullable
```

| Exception | Condition |
|---|---|
| `ArgumentNullException` | `null` or empty string passed to constructor |
| `InvalidOperationException` | `null` assigned via implicit operator — use `LandLine?` |
| `ArgumentOutOfRangeException` | format does not match the ANATEL pattern, or input longer than 30 characters |

### Properties

`Raw` always returns the canonical form `CountryCode + AreaCode + Number`, regardless of the input format.
`CountryCode` is `55` when the input has no DDI.

```csharp
LandLine landLine = "5136352520";

Console.WriteLine(landLine.Raw);         // 555136352520
Console.WriteLine(landLine.CountryCode); // 55
Console.WriteLine(landLine.AreaCode);    // 51
Console.WriteLine(landLine.Number);      // 36352520
Console.WriteLine(landLine.ToString());  // +55 (51) 3635-2520
```

---

## Mobile

Brazilian mobile phone number in ANATEL standard format.
First digit of the local number must be 9 (total of 9 digits).

Accepted patterns (DDI `55` optional, DDD required, punctuation and spaces flexible):

```
^(\+?55 ?)? ?(\([1-9]{2}\)|[1-9]{2}) ?(9[0-9]{4}[- ]?[0-9]{4})$
```

`Mobile` implements `IPhoneNumber` (`Raw`, `CountryCode`, `AreaCode`, `Number`). It has no static
`IsValid` or `StripMask` helper. Inputs longer than 30 characters are rejected.

### Creation

```csharp
var mobile = new Mobile("51936351064");

// multiple input formats accepted
Mobile mobile = "+55(51)93635-1064";
Mobile mobile = "+55 (51) 93635-1064";
Mobile mobile = "51 93635 1064";

Mobile? mobile = null; // nullable
```

| Exception | Condition |
|---|---|
| `ArgumentNullException` | `null` or empty string passed to constructor |
| `InvalidOperationException` | `null` assigned via implicit operator — use `Mobile?` |
| `ArgumentOutOfRangeException` | format does not match the ANATEL pattern, or input longer than 30 characters |

### Properties

`Raw` always returns the canonical form `CountryCode + AreaCode + Number`, regardless of the input format.
`CountryCode` is `55` when the input has no DDI.

```csharp
Mobile mobile = "51936351064";

Console.WriteLine(mobile.Raw);         // 5551936351064
Console.WriteLine(mobile.CountryCode); // 55
Console.WriteLine(mobile.AreaCode);    // 51
Console.WriteLine(mobile.Number);      // 936351064
Console.WriteLine(mobile.ToString());  // +55 (51) 93635-1064
```

---

## Email

Email address validated against a practical subset of RFC 5321/5322.
Normalized to **lowercase** on construction — leading/trailing whitespace is stripped automatically.

- Local part: up to 64 characters; cannot start or end with `.`; no consecutive dots.
- Total address: up to 254 characters (RFC 5321).
- Domain: must contain at least one dot; labels separated by `.` follow standard DNS rules.

### Creation

```csharp
var email = new Email("user@example.com");
var email = new Email("User@Example.COM"); // normalized to user@example.com

Email email = "user@example.com"; // implicit operator
Email? email = null;              // nullable
```

| Exception | Condition |
|---|---|
| `ArgumentNullException` | `null` passed to constructor |
| `InvalidOperationException` | `null` assigned via implicit operator — use `Email?` |
| `ArgumentOutOfRangeException` | empty or invalid format, local part > 64 chars, total > 254 chars, or input > 320 chars before trimming |

### Properties

```csharp
Email email = "user.name@example.com.br";

Console.WriteLine((string)email);    // user.name@example.com.br
Console.WriteLine(email.ToString()); // user.name@example.com.br
Console.WriteLine(email.Local);      // user.name
Console.WriteLine(email.Domain);     // example.com.br
```

### Static helpers

```csharp
Email.IsValid("user@example.com");      // true
Email.IsValid("User@Example.COM");      // true  (case-insensitive)
Email.IsValid("user@example");          // false (no dot in domain)
Email.IsValid(".user@example.com");     // false (local starts with dot)
Email.IsValid("user..name@example.com");// false (consecutive dots)
Email.IsValid(null);                    // false
```

---

## CardNumber

Payment card number validated via the Luhn algorithm (mod 10).
Accepts 13 to 19 digits. Digits only: spaces, hyphens and other characters are rejected.

### Creation

```csharp
var card = new CardNumber("4929622041254286");
CardNumber card = "4929622041254286"; // implicit operator
```

| Exception | Condition |
|---|---|
| `ArgumentNullException` | `null` passed to constructor or assigned via implicit operator |
| `ArgumentException` | non-digit characters, invalid length, or Luhn check fails |

### Properties

`ToString()` returns the card number with all but the last 4 digits masked, making it
safe to emit in logs and structured output. Use `ToFormatted()` to obtain the full
formatted number when the unmasked value is required.

```csharp
CardNumber card = "4929622041254286";

Console.WriteLine((string)card);       // 4929622041254286  (raw digits)
Console.WriteLine(card.ToString());    // **** **** **** 4286  (masked — safe for logs)
Console.WriteLine(card.ToFormatted()); // 4929 6220 4125 4286
```

> **Caution:** the implicit conversion to `string` returns the full number. A method that takes a `string`
> parameter uses that conversion: `Console.WriteLine(card)` writes `4929622041254286`, not the masked value.
> Call `ToString()` or use string interpolation (`$"{card}"`) when you write a card number to a log.

### Static helpers

```csharp
CardNumber.IsValid("4929622041254286"); // true
CardNumber.IsValid("49538528316877");   // false (Luhn fail)
CardNumber.IsValid("123");             // false (too short)
CardNumber.IsValid(null);              // false
```

---

## JSON converters

All nine value objects carry a `[JsonConverter]` attribute on the struct itself.
`System.Text.Json` discovers the converter automatically — no property annotation
or `options.Converters.Add()` call is needed.

| Type | Converter | Wire format |
|---|---|---|
| `CPF` | `CpfConverter` | `"52998224725"` |
| `CNPJ` | `CnpjConverter` | `"11222333000181"` |
| `Mobile` | `MobileConverter` | `"5551985680052"` |
| `LandLine` | `LandLineConverter` | `"555136352520"` |
| `CardNumber` | `CardNumberConverter` | `"4929622041254286"` |
| `CEP` | `CepConverter` | `"01310100"` |
| `PIS` | `PisConverter` | `"12345678919"` |
| `Email` | `EmailConverter` | `"user@example.com"` |
| `CNH` | `CnhConverter` | `"84718735264"` |

All converters serialize as a **plain JSON string** — the canonical unformatted value, never a
display mask (e.g. `PIS` as `"12345678919"`, not `"123.45678.91-9"`). `Email` is always serialized
in normalized (lowercase) form, regardless of the original casing used when the object was created.
`CardNumber` is serialized as the full, unmasked number.

```csharp
public class Subscriber
{
    public CPF        Cpf        { get; set; }
    public CNPJ?      Cnpj       { get; set; }
    public Mobile     Mobile     { get; set; }
    public LandLine?  LandLine   { get; set; }
    public CardNumber CardNumber { get; set; }
    public CEP?       Cep        { get; set; }
    public PIS?       Pis        { get; set; }
    public Email?     Email      { get; set; }
    public CNH?       Cnh        { get; set; }
}

// just works — no [JsonConverter] annotations required
var json   = JsonSerializer.Serialize(subscriber);
var result = JsonSerializer.Deserialize<Subscriber>(json);
```

### Null handling

| Scenario | Behavior |
|---|---|
| JSON `null` for nullable property (`T?`) | returns `null` |
| JSON `null` for non-nullable property (`T`) | `JsonException` |
| Non-string token (number, boolean, object) | `JsonException` |
| Invalid value (bad format, wrong check digits) | constructor exception propagates |

```csharp
// nullable — null JSON produces null value
CNPJ?    cnpj    = JsonSerializer.Deserialize<CNPJ?>("null");    // null
LandLine? line   = JsonSerializer.Deserialize<LandLine?>("null"); // null

// non-nullable — null JSON throws
JsonSerializer.Deserialize<CPF>("null");  // JsonException
```

---

## Playground

A **Blazor WebAssembly** playground runs the real package in your browser — for every value object
it shows validation, the `ToString()` mask, the decomposed properties, the serialized JSON, and the
exception thrown on invalid input.

**🔗 Live demo:** https://m4cm3nz.github.io/Person.Model.ValueObjects/

Run it locally:

```bash
dotnet run --project Person.Model.ValueObjects.Playground
```

Then open `http://localhost:5008`.

The project lives in [`Person.Model.ValueObjects.Playground/`](https://github.com/m4cm3nz/Person.Model.ValueObjects/tree/master/Person.Model.ValueObjects.Playground)
and references the library directly, so it always reflects real behaviour. It is published to GitHub
Pages by [`.github/workflows/pages.yml`](https://github.com/m4cm3nz/Person.Model.ValueObjects/blob/master/.github/workflows/pages.yml)
on every push to `master` that changes the playground, the library or that workflow. To surface a new value
object, add an entry to `DemoCatalog`.

---

## Support

If this package saved you time, consider buying me a coffee ☕ — it helps keep the project maintained.

**[☕ Buy me a coffee](https://buymeacoffee.com/rmcmenzc)**

## Compatibility and versioning

| Package version | Target framework | Status |
|---|---|---|
| 10.x | net10.0 | Supported |
| 8.x | net8.0 | Not supported (.NET 8 support ended on 2026-11-10) |
| 2.x | net5.0 | Not supported (.NET 5 support ended on 2022-05-10) |
| 1.x | netstandard2.1 | Not supported |

Use 10.0.1 or later: the 10.0.0 package was built from an earlier state and is missing `CpfConverter`,
`CnpjConverter` and the `[JsonConverter]` attributes (see the
[CHANGELOG](https://github.com/m4cm3nz/Person.Model.ValueObjects/blob/master/CHANGELOG.md)).

The major version follows the .NET version (8.x → net8.0, 10.x → net10.0). Minor and patch versions follow
Semantic Versioning: they never break the public API. Breaking changes only ship in a major version, are listed
under "Breaking changes" in the [CHANGELOG](https://github.com/m4cm3nz/Person.Model.ValueObjects/blob/master/CHANGELOG.md), and come with migration notes. Members are marked
`[Obsolete]` for at least one minor version before they are removed.

## Migration

- **From 8.x to 10.x:** see "Upgrading from 8.x" below. Version 10.0.2 restored the 8.0.0 members and JSON
  read compatibility. The "Breaking changes" of
  [10.0.0 in the CHANGELOG](https://github.com/m4cm3nz/Person.Model.ValueObjects/blob/master/CHANGELOG.md#1000---2026-06-09)
  list what changed in 10.0.0. In short (the items marked "restored" work again in 10.0.2, see below):
  - `[Serializable]` was removed from all value objects.
  - `CNPJ`: lowercase letters throw `ArgumentOutOfRangeException` instead of being silently uppercased, and
    `ToString()` uses the alphanumeric mask for all formats (`AB.123.456/0001-10`).
  - `CNPJ` and `CPF`: `IsNumeric`, `IsFourteenLength` / `IsElevenLength`, `IsOutOfRange`, `GetNumberFrom` and
    `GetCheckNumberFrom` were removed in 10.0.0 (restored, `[Obsolete]`, in 10.0.2). Use `CPF.IsValid` and the
    `Number` and `CheckNumber` properties.
  - `LandLine` and `Mobile`: `Raw` always returns `CountryCode + AreaCode + Number`, `ToString()` returns
    `+55 (51) 3635-2520` (was `+55 (51 3635 2520)`), and `GetOnlyNumbersFrom` was removed in 10.0.0 (restored, `[Obsolete]`, in 10.0.2).
  - `LandLineConverter` and `MobileConverter` write a plain JSON string instead of a JSON object. Payloads
    written by 8.x are read again since 10.0.2 (see below), but 10.x writes strings. `LandLineConverter` is now a `JsonConverter<LandLine>`; property-level
    `[JsonConverter(typeof(LandLineConverter))]` annotations remain valid but are no longer needed.
  - `CardNumber.Number` was removed: use `(string)card`. `CardNumber.ToString()` returns the masked number:
    use `ToFormatted()` for the full number.

### Upgrading from 8.x

Since 10.0.2, code and data of 8.0.0 keep working with 10.x:

- **Restored members.** The members that 10.0.0 removed are back with the 8.0.0 signatures and behavior, marked
  `[Obsolete]`: `CPF` and `CNPJ` (`IsOutOfRange`, `IsNumeric`, `IsElevenLength` / `IsFourteenLength`,
  `GetNumberFrom`, `GetCheckNumberFrom`), `LandLine.GetOnlyNumbersFrom`, `Mobile.GetOnlyNumbersFrom` and
  `Json.PhoneNumberFactory.Write`. The setters of `CPF.Number`, `CPF.CheckNumber` and `Mobile.CountryCode` are back
  too (C# cannot mark a setter alone as `[Obsolete]`: their XML docs say not to use them). Plan to move off them: a future major
  version will remove them. One difference stays: `Json.LandLineConverter` derives from `JsonConverter<LandLine>`
  (8.0.0: `JsonConverter<LandLine?>`). `[JsonConverter(typeof(LandLineConverter))]` and
  `options.Converters.Add(new LandLineConverter())` work with both.
- **JSON read.** The converters of `CPF`, `CNPJ`, `Mobile` and `LandLine` accept the 10.x string and the object
  that 8.0.0 wrote: `{"Number":"..","CheckNumber":".."}` for `CPF` and `CNPJ`, and
  `{"Raw":"..","CountryCode":"..","AreaCode":"..","Number":".."}` for `Mobile` and `LandLine` (read from `Raw`).
- **JSON write.** 10.x still writes strings. If a service that runs 8.0.0 reads your JSON, opt in to the 8.0.0 shape:

  ```csharp
  using Person.Model.ValueObjects.Json;

  var options = new JsonSerializerOptions().UseLegacyJsonFormat();
  var json = JsonSerializer.Serialize(subscriber, options);
  // "Cpf":{"Number":"529982247","CheckNumber":"25"}, "Mobile":{"Raw":"5551936351064","CountryCode":"55",...}
  ```

  In the phone objects, `Raw` is the canonical digits-only form, because 10.x does not keep the original input
  (8.0.0 wrote the text as the caller typed it). Call it before the first serialization: `JsonSerializerOptions`
  is read-only after first use.

## Building and testing

```bash
dotnet build
dotnet test
```

The tests use NUnit and need no external service. `dotnet build` does not create a package. To build the
package, run:

```bash
dotnet pack Person.Model.ValueObjects/Person.Model.ValueObjects.csproj -c Release
```

`dotnet pack` also runs package validation against the last published version and fails when the public API
breaks. To check the public API against 8.0.0, run `eng/check-api-compat.sh` (it needs the .NET 10 SDK and network
access; CI runs it on every change).

## Contributing

Contributions are welcome. See [CONTRIBUTING.md](https://github.com/m4cm3nz/Person.Model.ValueObjects/blob/master/CONTRIBUTING.md).

## License

MIT. See [LICENSE](https://github.com/m4cm3nz/Person.Model.ValueObjects/blob/master/LICENSE).
