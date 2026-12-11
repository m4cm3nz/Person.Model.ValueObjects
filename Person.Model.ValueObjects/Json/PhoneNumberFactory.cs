using System;
using System.Text.Json;

namespace Person.Model.ValueObjects.Json
{
    public class PhoneNumberFactory
    {
        public static Mobile CreateMobile(ref Utf8JsonReader reader) =>
            reader.TokenType == JsonTokenType.StartObject
                ? new(LegacyJson.ReadPhoneRaw(ref reader, "Mobile")) // 8.0.0 shape
                : new(reader.GetString()!);

        public static LandLine? CreateLandLine(ref Utf8JsonReader reader)
        {
            if (reader.TokenType == JsonTokenType.Null) return null;
            if (reader.TokenType == JsonTokenType.StartObject)
                return new LandLine(LegacyJson.ReadPhoneRaw(ref reader, "LandLine")); // 8.0.0 shape
            return new LandLine(reader.GetString()!);
        }

        /// <summary>
        /// Writes the 8.0.0 JSON object of a phone number: <c>{"Raw":"..","CountryCode":"..","AreaCode":"..","Number":".."}</c>.
        /// </summary>
        [Obsolete("Kept for compatibility with 8.0.0. To write the 8.0.0 shape through System.Text.Json, call JsonSerializerOptions.UseLegacyJsonFormat(); the default converters write the 10.x string. A future major version will remove it.")]
        public static void Write(Utf8JsonWriter writer, IPhoneNumber value) =>
            LegacyJson.WritePhone(writer, value);

        public static void WriteString(Utf8JsonWriter writer, string raw) =>
            writer.WriteStringValue(raw);
    }
}
