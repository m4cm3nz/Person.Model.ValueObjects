using System;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Person.Model.ValueObjects.Json;

namespace Person.Model.ValueObjects
{
    /// <summary>
    /// Immutable value object representing a valid Brazilian mobile phone number.
    /// Accepts DDI +55 (optional), a two-digit area code (DDD), and a local number
    /// following the ANATEL standard for mobile phones (first digit must be 9, 9 digits total).
    /// <para>
    /// <see cref="Raw"/> always returns the canonical form <c>CountryCode + AreaCode + Number</c>,
    /// regardless of the input format.
    /// </para>
    /// </summary>
    [JsonConverter(typeof(MobileConverter))]
    public struct Mobile : IPhoneNumber, IEquatable<Mobile>
    {
        private const int MaxInputLength = 30;
        private const string InvalidMessage =
            "O celular informado é inválido ou está em um formato incorreto.";

        /// <summary>Canonical form: <c>CountryCode + AreaCode + Number</c> (digits only).</summary>
        public string Raw { get; }

        /// <summary>
        /// Country calling code (DDI). Defaults to <c>"55"</c> when not supplied in the input.
        /// The setter is kept for compatibility with 8.0.0. It does not validate the value and does not change <see cref="Raw"/>.
        /// </summary>
        public string CountryCode
        {
            get => _countryCode;
            [Obsolete("Kept for compatibility with 8.0.0. The setter does not validate the value. Create a new Mobile instead.")]
            set => _countryCode = value;
        }

        private string _countryCode;

        /// <summary>Two-digit area code (DDD).</summary>
        public string AreaCode { get; }

        /// <summary>Nine-digit local number (must start with 9).</summary>
        public string Number { get; }

        /// <summary>
        /// Constructs a Mobile from a string in any accepted format.
        /// </summary>
        /// <exception cref="ArgumentNullException">When <paramref name="phoneNumber"/> is null or empty.</exception>
        /// <exception cref="ArgumentOutOfRangeException">When the format does not match the ANATEL pattern.</exception>
        public Mobile(string phoneNumber)
        {
            if (string.IsNullOrEmpty(phoneNumber))
                throw new ArgumentNullException(nameof(phoneNumber));

            if (phoneNumber.Length > MaxInputLength)
                throw new ArgumentOutOfRangeException(nameof(phoneNumber), InvalidMessage);

            var match = Patterns.MobilePattern().Match(phoneNumber);

            if (!match.Success)
                throw new ArgumentOutOfRangeException(nameof(phoneNumber), InvalidMessage);

            var country = PhoneNumberHelper.ExtractDigits(match.Groups[1].Value);

            _countryCode = string.IsNullOrEmpty(country) ? PhoneNumberHelper.DefaultCountryCode : country;
            AreaCode = PhoneNumberHelper.ExtractDigits(match.Groups[2].Value);
            Number = PhoneNumberHelper.ExtractDigits(match.Groups[3].Value);
            Raw = _countryCode + AreaCode + Number;
        }

        /// <summary>Returns the phone number formatted as: <c>+55 (51) 93635-1064</c>.</summary>
        public override string ToString() => Raw is null
            ? string.Empty
            : $"+{CountryCode} ({AreaCode}) {Number[..5]}-{Number[5..]}";

        public static implicit operator string(Mobile phone) => phone.Raw;

        /// <exception cref="InvalidOperationException">
        /// Thrown when <see langword="null"/> is assigned via implicit conversion.
        /// Use <see cref="Nullable{Mobile}"/> to represent the absence of a value.
        /// </exception>
        public static implicit operator Mobile(string phone)
        {
            _ = phone ?? throw new InvalidOperationException(
                $"Para valores nulos utilize Nullable<{typeof(Mobile).Name}>.");

            return new Mobile(phone);
        }

        /// <summary>8.0.0 helper: the digits of <paramref name="value"/>, concatenated.</summary>
        [Obsolete("Kept for compatibility with 8.0.0. Read the Raw, CountryCode, AreaCode and Number properties of the value object instead. A future major version will remove it.")]
        public static string GetOnlyNumbersFrom(string value) =>
            string.Join(null, Regex.Matches(value, @"[0-9]+"));

        public bool Equals(Mobile other) => Raw == other.Raw;
        public override bool Equals(object? obj) => obj is Mobile other && Equals(other);
        public override int GetHashCode() => Raw?.GetHashCode() ?? 0;
        public static bool operator ==(Mobile left, Mobile right) => left.Equals(right);
        public static bool operator !=(Mobile left, Mobile right) => !left.Equals(right);
    }
}
