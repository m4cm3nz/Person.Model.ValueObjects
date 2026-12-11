using NUnit.Framework;
using Person.Model.ValueObjects.Json;
using System;
using System.IO;
using System.Text;
using System.Text.Json;

namespace Person.Model.ValueObjects.Tests
{
    /// <summary>
    /// Compatibility with 8.0.0 (issue #40): the restored members behave as in 8.0.0, the converters read the
    /// 8.0.0 JSON and 10.x JSON, and the legacy write option produces the 8.0.0 shape.
    /// <para>
    /// The JSON fixtures were produced with the real published package: a throwaway console project
    /// (net8.0) referenced Person.Model.ValueObjects 8.0.0 from nuget.org and serialized each value with
    /// System.Text.Json, as 8.0.0 clients did. <c>MobileConverter</c> and <c>LandLineConverter</c> were added to
    /// <c>JsonSerializerOptions.Converters</c> (8.0.0 has no <c>[JsonConverter]</c> attribute on the types);
    /// <c>CPF</c> and <c>CNPJ</c> used default options. The expected values of the restored members were
    /// observed the same way.
    /// </para>
    /// </summary>
    [TestFixture]
    internal class Compatibility800Tests
    {
        // --- 8.0.0 output (Person.Model.ValueObjects 8.0.0, System.Text.Json on .NET 8) -----------------
        // CPF("52998224725") with default options.
        private const string Cpf800 = """{"Number":"529982247","CheckNumber":"25"}""";
        // CNPJ("11222333000181") with default options.
        private const string Cnpj800 = """{"Number":"112223330001","CheckNumber":"81"}""";
        // Mobile("(51) 93635-1064") with MobileConverter. 8.0.0 kept the original input in Raw.
        private const string Mobile800 = """{"Raw":"(51) 93635-1064","CountryCode":"55","AreaCode":"51","Number":"936351064"}""";
        // Mobile("+55 51 93635-1064") with MobileConverter.
        private const string MobileWithCountry800 = """{"Raw":"+55 51 93635-1064","CountryCode":"55","AreaCode":"51","Number":"936351064"}""";
        // LandLine("+55 51 3635-2520") with LandLineConverter (the same output for LandLine? with a value).
        private const string LandLine800 = """{"Raw":"+55 51 3635-2520","CountryCode":"55","AreaCode":"51","Number":"36352520"}""";

        // Written by 10.0.2 with UseLegacyJsonFormat() and read back with the real 8.0.0 package (MobileConverter and
        // LandLineConverter registered): 8.0.0 parsed these strings into the same CountryCode, AreaCode and Number.
        // The digits-only Raw is accepted by the 8.0.0 constructors.
        private const string Mobile10Legacy = """{"Raw":"5551936351064","CountryCode":"55","AreaCode":"51","Number":"936351064"}""";
        private const string LandLine10Legacy = """{"Raw":"555136352520","CountryCode":"55","AreaCode":"51","Number":"36352520"}""";

        private const string CpfValue = "52998224725";
        private const string CnpjValue = "11222333000181";

        private class Dto
        {
            public CPF Cpf { get; set; }
            public CNPJ Cnpj { get; set; }
            public Mobile Mobile { get; set; }
            public LandLine? LandLine { get; set; }
        }

        private static JsonSerializerOptions Legacy() => new JsonSerializerOptions().UseLegacyJsonFormat();

        // ------------------------------------------------------------------ //
        // Read: the 8.0.0 shape and the 10.x string                          //
        // ------------------------------------------------------------------ //

        [Test]
        public void Cpf_ReadsThe800Object() =>
            Assert.That(JsonSerializer.Deserialize<CPF>(Cpf800), Is.EqualTo(new CPF(CpfValue)));

        [Test]
        public void Cnpj_ReadsThe800Object() =>
            Assert.That(JsonSerializer.Deserialize<CNPJ>(Cnpj800), Is.EqualTo(new CNPJ(CnpjValue)));

        [TestCase(Mobile800)]
        [TestCase(MobileWithCountry800)]
        public void Mobile_ReadsThe800Object(string json) =>
            Assert.That(JsonSerializer.Deserialize<Mobile>(json), Is.EqualTo(new Mobile("51936351064")));

        [Test]
        public void LandLine_ReadsThe800Object()
        {
            Assert.That(JsonSerializer.Deserialize<LandLine>(LandLine800), Is.EqualTo(new LandLine("+55 51 3635-2520")));
            Assert.That(JsonSerializer.Deserialize<LandLine?>(LandLine800), Is.EqualTo(new LandLine("+55 51 3635-2520")));
        }

        [Test]
        public void Dto_ReadsTheWholeObjectInThe800Shape()
        {
            var json = $$"""{"Cpf":{{Cpf800}},"Cnpj":{{Cnpj800}},"Mobile":{{Mobile800}},"LandLine":{{LandLine800}}}""";

            var result = JsonSerializer.Deserialize<Dto>(json)!;

            Assert.That(result.Cpf, Is.EqualTo(new CPF(CpfValue)));
            Assert.That(result.Cnpj, Is.EqualTo(new CNPJ(CnpjValue)));
            Assert.That(result.Mobile, Is.EqualTo(new Mobile("51936351064")));
            Assert.That(result.LandLine, Is.EqualTo(new LandLine("+55 51 3635-2520")));
        }

        [Test]
        public void Dto_ReadsTheWholeObjectInThe10Shape()
        {
            const string json = """{"Cpf":"52998224725","Cnpj":"11222333000181","Mobile":"51936351064","LandLine":"555136352520"}""";

            var result = JsonSerializer.Deserialize<Dto>(json)!;

            Assert.That(result.Cpf, Is.EqualTo(new CPF(CpfValue)));
            Assert.That(result.Cnpj, Is.EqualTo(new CNPJ(CnpjValue)));
            Assert.That(result.Mobile, Is.EqualTo(new Mobile("51936351064")));
            Assert.That(result.LandLine, Is.EqualTo(new LandLine("+55 51 3635-2520")));
        }

        [Test]
        public void Dto_NullNullableLandLineStillReadsAsNull() =>
            Assert.That(JsonSerializer.Deserialize<Dto>("""{"LandLine":null,"Cpf":"52998224725"}""")!.LandLine, Is.Null);

        [Test]
        public void Phone_ReadIgnoresTheOtherPropertiesAndTheirOrder() =>
            Assert.That(
                JsonSerializer.Deserialize<Mobile>("""{"Number":{"x":[1,2]},"CountryCode":"55","Raw":"51936351064"}"""),
                Is.EqualTo(new Mobile("51936351064")));

        [TestCase("""{"CountryCode":"55"}""")]
        [TestCase("""{"Raw":null}""")]
        public void Phone_ObjectWithoutRawThrowsJsonException(string json)
        {
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Mobile>(json));
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<LandLine>(json));
        }

        [TestCase("""{"Number":"529982247"}""")]
        [TestCase("""{"CheckNumber":"25"}""")]
        [TestCase("{}")]
        public void CpfAndCnpj_ObjectWithoutBothPropertiesThrowsJsonException(string json)
        {
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<CPF>(json));
            Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<CNPJ>(json));
        }

        [Test]
        public void PhoneNumberFactory_ReadsBothShapes()
        {
            var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(Mobile800));
            reader.Read();
            Assert.That(PhoneNumberFactory.CreateMobile(ref reader), Is.EqualTo(new Mobile("51936351064")));

            reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(LandLine800));
            reader.Read();
            Assert.That(PhoneNumberFactory.CreateLandLine(ref reader), Is.EqualTo(new LandLine("+55 51 3635-2520")));

            reader = new Utf8JsonReader(Encoding.UTF8.GetBytes("\"51936351064\""));
            reader.Read();
            Assert.That(PhoneNumberFactory.CreateMobile(ref reader), Is.EqualTo(new Mobile("51936351064")));
        }

        // ------------------------------------------------------------------ //
        // Write: the default stays a string                                  //
        // ------------------------------------------------------------------ //

        [Test]
        public void DefaultWriteIsStillAString()
        {
            Assert.That(JsonSerializer.Serialize(new CPF(CpfValue)), Is.EqualTo("\"52998224725\""));
            Assert.That(JsonSerializer.Serialize(new CNPJ(CnpjValue)), Is.EqualTo("\"11222333000181\""));
            Assert.That(JsonSerializer.Serialize(new Mobile("(51) 93635-1064")), Is.EqualTo("\"5551936351064\""));
            Assert.That(JsonSerializer.Serialize(new LandLine("+55 51 3635-2520")), Is.EqualTo("\"555136352520\""));
            Assert.That(JsonSerializer.Serialize((LandLine?)new LandLine("+55 51 3635-2520")), Is.EqualTo("\"555136352520\""));
        }

        // ------------------------------------------------------------------ //
        // Write: the opt-in legacy format                                    //
        // ------------------------------------------------------------------ //

        [Test]
        public void LegacyWrite_CpfAndCnpjMatchThe800Json()
        {
            Assert.That(JsonSerializer.Serialize(new CPF(CpfValue), Legacy()), Is.EqualTo(Cpf800));
            Assert.That(JsonSerializer.Serialize(new CNPJ(CnpjValue), Legacy()), Is.EqualTo(Cnpj800));
        }

        [Test]
        public void LegacyWrite_PhonesHaveThe800ShapeWithCanonicalRaw()
        {
            // 8.0.0 kept the original input in Raw; 10.x keeps only the canonical digits.
            // Every other property, and the property order, are the same as in 8.0.0.
            Assert.That(JsonSerializer.Serialize(new Mobile("(51) 93635-1064"), Legacy()), Is.EqualTo(Mobile10Legacy));
            Assert.That(JsonSerializer.Serialize(new Mobile("+55 51 93635-1064"), Legacy()), Is.EqualTo(Mobile10Legacy));
            Assert.That(JsonSerializer.Serialize(new LandLine("+55 51 3635-2520"), Legacy()), Is.EqualTo(LandLine10Legacy));
            Assert.That(JsonSerializer.Serialize((LandLine?)new LandLine("+55 51 3635-2520"), Legacy()), Is.EqualTo(LandLine10Legacy));
            Assert.That(JsonSerializer.Serialize((LandLine?)null, Legacy()), Is.EqualTo("null"));
        }

        [Test]
        public void LegacyWrite_RoundTripsAndTheOptionsStillReadStrings()
        {
            var options = Legacy();
            var original = new Dto
            {
                Cpf = CpfValue, Cnpj = CnpjValue, Mobile = "51936351064", LandLine = "+55 51 3635-2520",
            };

            var json = JsonSerializer.Serialize(original, options);
            var result = JsonSerializer.Deserialize<Dto>(json, options)!;

            Assert.That(json, Does.Contain("\"Number\":\"529982247\"").And.Contain("\"Raw\":\"5551936351064\""));
            Assert.That(result.Cpf, Is.EqualTo(original.Cpf));
            Assert.That(result.Cnpj, Is.EqualTo(original.Cnpj));
            Assert.That(result.Mobile, Is.EqualTo(original.Mobile));
            Assert.That(result.LandLine, Is.EqualTo(original.LandLine));
            Assert.That(JsonSerializer.Deserialize<CPF>("\"52998224725\"", options), Is.EqualTo(original.Cpf));
        }

        [Test]
        public void LegacyWrite_WinsOverConvertersAddedBefore()
        {
            var options = new JsonSerializerOptions();
            options.Converters.Add(new MobileConverter());
            options.UseLegacyJsonFormat();

            Assert.That(JsonSerializer.Serialize(new Mobile("51936351064"), options), Does.StartWith("{\"Raw\""));
        }

        [Test]
        public void LegacyWrite_DoesNotAffectOtherOptions()
        {
            _ = Legacy();
            Assert.That(JsonSerializer.Serialize(new CPF(CpfValue)), Is.EqualTo("\"52998224725\""));
        }

        [Test]
        public void LegacyWrite_RejectsDefaultValues()
        {
            Assert.Throws<JsonException>(() => JsonSerializer.Serialize(default(CPF), Legacy()));
            Assert.Throws<JsonException>(() => JsonSerializer.Serialize(default(CNPJ), Legacy()));
            Assert.Throws<JsonException>(() => JsonSerializer.Serialize(default(Mobile), Legacy()));
            Assert.Throws<JsonException>(() => JsonSerializer.Serialize(default(LandLine), Legacy()));
        }

        [Test]
        public void UseLegacyJsonFormat_ThrowsOnNullOptions() =>
            Assert.Throws<ArgumentNullException>(() => LegacyJsonOptionsExtensions.UseLegacyJsonFormat(null!));

        [Test]
        public void PhoneNumberFactoryWrite_WritesThe800Object()
        {
            using var stream = new MemoryStream();
            using (var writer = new Utf8JsonWriter(stream))
                PhoneNumberFactory.Write(writer, new Mobile("51936351064"));

            Assert.That(Encoding.UTF8.GetString(stream.ToArray()),
                Is.EqualTo("""{"Raw":"5551936351064","CountryCode":"55","AreaCode":"51","Number":"936351064"}"""));
        }

        // ------------------------------------------------------------------ //
        // Restored members (values observed on the 8.0.0 package)            //
        // ------------------------------------------------------------------ //

        [Test]
        public void Cpf_RestoredStaticHelpers()
        {
            Assert.That(CPF.IsOutOfRange("123"), Is.True);
            Assert.That(CPF.IsOutOfRange("52998224725"), Is.False);
            Assert.That(CPF.IsOutOfRange("5299822472a"), Is.True);
            Assert.That(CPF.IsNumeric("123"), Is.True);
            Assert.That(CPF.IsNumeric("12a"), Is.False);
            Assert.That(CPF.IsElevenLength("52998224725"), Is.True);
            Assert.That(CPF.IsElevenLength("1"), Is.False);
            Assert.That(CPF.GetNumberFrom("52998224725"), Is.EqualTo("529982247"));
            Assert.That(CPF.GetCheckNumberFrom("52998224725"), Is.EqualTo("25"));
            Assert.That(CPF.GetNumberFrom("52998224700"), Is.EqualTo("529982247"), "does not validate the check digits");
        }

        [Test]
        public void Cpf_RestoredHelpersThrowTheSameExceptionsAs800()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CPF.GetNumberFrom("123"));
            Assert.Throws<ArgumentNullException>(() => CPF.GetNumberFrom(null!));
            Assert.Throws<ArgumentNullException>(() => CPF.IsNumeric(null!));
            Assert.Throws<NullReferenceException>(() => CPF.IsElevenLength(null!));
        }

        [Test]
        public void Cnpj_RestoredStaticHelpers()
        {
            Assert.That(CNPJ.IsOutOfRange("11222333000181"), Is.False);
            Assert.That(CNPJ.IsOutOfRange("1122233300018"), Is.True);
            Assert.That(CNPJ.IsNumeric("1a"), Is.False);
            Assert.That(CNPJ.IsNumeric("12"), Is.True);
            Assert.That(CNPJ.IsFourteenLength("11222333000181"), Is.True);
            Assert.That(CNPJ.IsFourteenLength("1"), Is.False);
            Assert.That(CNPJ.GetNumberFrom("11222333000181"), Is.EqualTo("112223330001"));
            Assert.That(CNPJ.GetCheckNumberFrom("11222333000181"), Is.EqualTo("81"));
        }

        [Test]
        public void Cnpj_RestoredHelpersThrowTheSameExceptionsAs800()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => CNPJ.GetCheckNumberFrom("12"));
            Assert.Throws<ArgumentNullException>(() => CNPJ.GetNumberFrom(null!));
            Assert.Throws<NullReferenceException>(() => CNPJ.IsOutOfRange(null!));
        }

        [Test]
        public void GetOnlyNumbersFrom_KeepsOnlyTheDigits()
        {
            Assert.That(Mobile.GetOnlyNumbersFrom("+55 (51) 9"), Is.EqualTo("55519"));
            Assert.That(LandLine.GetOnlyNumbersFrom("a1-b2"), Is.EqualTo("12"));
            Assert.That(Mobile.GetOnlyNumbersFrom(""), Is.EqualTo(""));
        }

        [Test]
        public void Cpf_RestoredSettersChangeTheValue()
        {
            var cpf = new CPF(CpfValue);
            var copy = cpf;

            copy.Number = "000000000";
            copy.CheckNumber = "11";

            Assert.That((string)copy, Is.EqualTo("00000000011"));
            Assert.That(copy.Number, Is.EqualTo("000000000"));
            Assert.That(copy.CheckNumber, Is.EqualTo("11"));
            Assert.That((string)cpf, Is.EqualTo(CpfValue), "the original copy is not affected");
        }

        [Test]
        public void Mobile_RestoredCountryCodeSetterChangesOnlyTheCountryCode()
        {
            var mobile = new Mobile("51936351064");

            mobile.CountryCode = "1";

            Assert.That(mobile.CountryCode, Is.EqualTo("1"));
            Assert.That(mobile.Raw, Is.EqualTo("5551936351064"), "8.0.0 did not change Raw either");
        }

        [Test]
        public void NewValuesStillValidateOnConstruction()
        {
            Assert.Throws<InvalidCastException>(() => _ = new CPF("52998224700"));
            Assert.Throws<ArgumentOutOfRangeException>(() => _ = new Mobile("123"));
        }
    }
}
