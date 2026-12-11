using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Person.Model.ValueObjects.Json
{
    /// <summary>
    /// Opt-in to the JSON shape that version 8.0.0 wrote.
    /// </summary>
    public static class LegacyJsonOptionsExtensions
    {
        /// <summary>
        /// Makes <paramref name="options"/> write <see cref="CPF"/>, <see cref="CNPJ"/>, <see cref="Mobile"/> and
        /// <see cref="LandLine"/> as the JSON objects that 8.0.0 wrote, instead of the JSON strings that 10.x writes.
        /// Use it only when a service that still runs 8.0.0 reads the JSON.
        /// <list type="bullet">
        ///   <item><description><see cref="CPF"/> and <see cref="CNPJ"/>: <c>{"Number":"..","CheckNumber":".."}</c></description></item>
        ///   <item><description><see cref="Mobile"/> and <see cref="LandLine"/>: <c>{"Raw":"..","CountryCode":"..","AreaCode":"..","Number":".."}</c>.
        ///   <c>Raw</c> is the canonical digits-only form (<c>CountryCode + AreaCode + Number</c>), because 10.x does not keep the original input.</description></item>
        /// </list>
        /// Reading is not affected: the converters always accept both the string and the 8.0.0 object.
        /// Call it before the first serialization: <see cref="JsonSerializerOptions"/> is read-only after first use.
        /// </summary>
        /// <returns>The same <paramref name="options"/>, for chaining.</returns>
        public static JsonSerializerOptions UseLegacyJsonFormat(this JsonSerializerOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);
            // Converters are matched in list order; insert at the start so these win over converters added earlier.
            options.Converters.Insert(0, new LegacyLandLineConverter());
            options.Converters.Insert(0, new LegacyMobileConverter());
            options.Converters.Insert(0, new LegacyCnpjConverter());
            options.Converters.Insert(0, new LegacyCpfConverter());
            return options;
        }

        private sealed class LegacyCpfConverter : JsonConverter<CPF>
        {
            private static readonly CpfConverter Default = new();
            public override bool HandleNull => true;

            public override CPF Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
                Default.Read(ref reader, typeToConvert, options);

            public override void Write(Utf8JsonWriter writer, CPF value, JsonSerializerOptions options)
            {
                if (((string)value) is null)
                    throw new JsonException("Cannot serialize a default (uninitialized) CPF.");
                LegacyJson.WriteNumberAndCheckNumber(writer, value.Number, value.CheckNumber);
            }
        }

        private sealed class LegacyCnpjConverter : JsonConverter<CNPJ>
        {
            private static readonly CnpjConverter Default = new();
            public override bool HandleNull => true;

            public override CNPJ Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
                Default.Read(ref reader, typeToConvert, options);

            public override void Write(Utf8JsonWriter writer, CNPJ value, JsonSerializerOptions options)
            {
                if (((string)value) is null)
                    throw new JsonException("Cannot serialize a default (uninitialized) CNPJ.");
                LegacyJson.WriteNumberAndCheckNumber(writer, value.Number, value.CheckNumber);
            }
        }

        private sealed class LegacyMobileConverter : JsonConverter<Mobile>
        {
            private static readonly MobileConverter Default = new();
            public override bool HandleNull => true;

            public override Mobile Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
                Default.Read(ref reader, typeToConvert, options);

            public override void Write(Utf8JsonWriter writer, Mobile value, JsonSerializerOptions options)
            {
                if (value.Raw is null)
                    throw new JsonException("Cannot serialize a default (uninitialized) Mobile.");
                LegacyJson.WritePhone(writer, value);
            }
        }

        private sealed class LegacyLandLineConverter : JsonConverter<LandLine>
        {
            private static readonly LandLineConverter Default = new();

            public override LandLine Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
                Default.Read(ref reader, typeToConvert, options);

            public override void Write(Utf8JsonWriter writer, LandLine value, JsonSerializerOptions options)
            {
                if (value.Raw is null)
                    throw new JsonException("Cannot serialize a default (uninitialized) LandLine.");
                LegacyJson.WritePhone(writer, value);
            }
        }
    }
}
