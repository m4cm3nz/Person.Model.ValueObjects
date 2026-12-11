using System;
using System.Text.Json;

namespace Person.Model.ValueObjects.Json
{
    /// <summary>
    /// The JSON shapes of version 8.0.0, shared by the converters (read) and by the legacy write option.
    /// <list type="bullet">
    ///   <item><description><c>Mobile</c> and <c>LandLine</c>: <c>{"Raw":"..","CountryCode":"..","AreaCode":"..","Number":".."}</c>, read from <c>Raw</c>.</description></item>
    ///   <item><description><c>CPF</c> and <c>CNPJ</c>: <c>{"Number":"..","CheckNumber":".."}</c>.</description></item>
    /// </list>
    /// </summary>
    internal static class LegacyJson
    {
        /// <summary>Reads an 8.0.0 phone object (reader on <c>StartObject</c>) and returns its <c>Raw</c> value.</summary>
        internal static string ReadPhoneRaw(ref Utf8JsonReader reader, string typeName)
        {
            string? raw = null;
            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                    return raw ?? throw new JsonException($"The JSON object for {typeName} has no \"Raw\" string property.");
                if (reader.TokenType != JsonTokenType.PropertyName) continue;

                var isRaw = reader.ValueTextEquals("Raw"u8);
                reader.Read();
                if (isRaw && reader.TokenType == JsonTokenType.String)
                    raw = reader.GetString();
                else
                    reader.Skip();
            }
            throw new JsonException($"Unexpected end of JSON while reading {typeName}.");
        }

        /// <summary>Reads an 8.0.0 CPF or CNPJ object (reader on <c>StartObject</c>) and returns <c>Number + CheckNumber</c>.</summary>
        internal static string ReadNumberAndCheckNumber(ref Utf8JsonReader reader, string typeName)
        {
            string? number = null, check = null;
            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject)
                {
                    if (number is null || check is null)
                        throw new JsonException($"The JSON object for {typeName} needs \"Number\" and \"CheckNumber\" string properties.");
                    return number + check;
                }
                if (reader.TokenType != JsonTokenType.PropertyName) continue;

                var isNumber = reader.ValueTextEquals("Number"u8);
                var isCheck = reader.ValueTextEquals("CheckNumber"u8);
                reader.Read();
                if (reader.TokenType == JsonTokenType.String && isNumber) number = reader.GetString();
                else if (reader.TokenType == JsonTokenType.String && isCheck) check = reader.GetString();
                else reader.Skip();
            }
            throw new JsonException($"Unexpected end of JSON while reading {typeName}.");
        }

        internal static void WritePhone(Utf8JsonWriter writer, IPhoneNumber value)
        {
            writer.WriteStartObject();
            writer.WriteString("Raw", value.Raw);
            writer.WriteString("CountryCode", value.CountryCode);
            writer.WriteString("AreaCode", value.AreaCode);
            writer.WriteString("Number", value.Number);
            writer.WriteEndObject();
        }

        internal static void WriteNumberAndCheckNumber(Utf8JsonWriter writer, string number, string checkNumber)
        {
            writer.WriteStartObject();
            writer.WriteString("Number", number);
            writer.WriteString("CheckNumber", checkNumber);
            writer.WriteEndObject();
        }
    }
}
