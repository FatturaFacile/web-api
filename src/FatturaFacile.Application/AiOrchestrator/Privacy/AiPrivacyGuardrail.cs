// <copyright file="AiPrivacyGuardrail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Application.AiOrchestrator.Orchestration;

namespace FatturaFacile.Application.AiOrchestrator.Privacy;

/// <summary>
/// Deterministic detection of the personal and financial identifiers of Swiss and Italian business text, and their reversible
/// replacement by placeholders (Laravel "AiPrivacyGuardrailMiddleware"): IBAN (country length and mod 97), e-mail, AHV number (EAN-13
/// check digit), UID, Partita IVA, Codice Fiscale, Swiss and Italian phone numbers and the names and addresses the caller passes as
/// entities. The order of the steps matters: what is already a placeholder is never matched again by a later step.
/// </summary>
public static partial class AiPrivacyGuardrail
{
    private const int MatchTimeoutMilliseconds = 2000;

    private static readonly Dictionary<string, int> IbanLengths = new(StringComparer.Ordinal)
    {
        ["CH"] = 21,
        ["LI"] = 21,
        ["IT"] = 27,
        ["DE"] = 22,
        ["FR"] = 27,
        ["AT"] = 20,
        ["ES"] = 24,
        ["GB"] = 22,
        ["NL"] = 18,
        ["BE"] = 16,
        ["LU"] = 20,
        ["PT"] = 25,
        ["IE"] = 22,
        ["SM"] = 27,
        ["MC"] = 27,
        ["DK"] = 18,
        ["SE"] = 24,
        ["NO"] = 15,
        ["FI"] = 18,
        ["PL"] = 28,
        ["CZ"] = 24,
        ["GR"] = 27,
    };

    private static readonly string[] EntityTypes = ["PERSON", "COMPANY", "ADDRESS"];

    [GeneratedRegex(@"\b[A-Z]{2}[0-9]{2}(?:[ ]?[A-Z0-9]{1,4}){3,12}\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex IbanCandidateRegex { get; }

    [GeneratedRegex(@"[A-Z0-9._%+\-]+@[A-Z0-9\-]+(?:\.[A-Z0-9\-]+)*\.[A-Z]{2,}", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex EmailRegex { get; }

    [GeneratedRegex(@"(?<![0-9])756[.\s]?[0-9]{4}[.\s]?[0-9]{4}[.\s]?[0-9]{2}(?![0-9])", RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex AhvRegex { get; }

    [GeneratedRegex("[^0-9]", RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex NonDigit { get; }

    [GeneratedRegex(@"\bCHE[-\s]?[0-9]{3}[.\s]?[0-9]{3}[.\s]?[0-9]{3}(?:\s?(?:MWST|TVA|IVA))?\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex UidRegex { get; }

    [GeneratedRegex(@"\bIT\s?[0-9]{11}\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex PrefixedVatRegex { get; }

    [GeneratedRegex(@"\b[A-Z]{6}[0-9LMNP-V]{2}[A-EHLMPR-T][0-9LMNP-V]{2}[A-Z][0-9LMNP-V]{3}[A-Z]\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex CodiceFiscaleRegex { get; }

    [GeneratedRegex(@"(?<![0-9.])[0-9]{11}(?![0-9])", RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex ElevenDigitsRegex { get; }

    [GeneratedRegex(@"(?:c\.?\s?f\.?|codice\s+fiscale|cod\.?\s+fisc\.?)\W*$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex FiscalCodeLabelRegex { get; }

    [GeneratedRegex(@"(?<![\w+])(?:\+|00)(?:41|39)(?:[\s.\-]?\(0\))?(?:[\s.\-]?[0-9]){8,11}(?![0-9])", RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex InternationalPhoneRegex { get; }

    [GeneratedRegex(@"(?<![0-9+])0[1-9][0-9](?:[\s.]?[0-9]){7}(?![0-9])", RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex SwissPhoneRegex { get; }

    [GeneratedRegex(@"(?<![0-9+])(?:3[0-9]{2}(?:[\s.\-]?[0-9]){6,7}|0[0-9]{1,3}[\s.\-]?[0-9]{5,8})(?![0-9])", RegexOptions.CultureInvariant, MatchTimeoutMilliseconds)]
    private static partial Regex ItalianPhoneRegex { get; }

    [GeneratedRegex(@"\[(?<name>[A-Za-z]+(?:_[A-Za-z]+)*_[0-9]{2,})\]", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, MatchTimeoutMilliseconds)]
    private static partial Regex PlaceholderRegex { get; }

    /// <summary>Replaces the personal data of a text by placeholders.</summary>
    /// <param name="text">The text.</param>
    /// <param name="vault">The vault that remembers the originals.</param>
    /// <param name="entities">The names and addresses the caller knows.</param>
    /// <returns>The scrubbed text.</returns>
    public static string Redact(string text, PiiRedactionVault vault, IReadOnlyList<AiEntity>? entities = null)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(vault);
        if (string.IsNullOrWhiteSpace(text))
        {
            return text;
        }

        var result = RedactEntities(text, vault, entities ?? []);
        result = RedactIbans(result, vault);
        result = EmailRegex.Replace(result, m => vault.TokenFor("EMAIL", m.Value));
        result = AhvRegex.Replace(result, m => Ean13Holds(NonDigit.Replace(m.Value, string.Empty)) ? vault.TokenFor("AHV", m.Value) : m.Value);
        result = UidRegex.Replace(result, m => vault.TokenFor("UID_CH", m.Value));
        result = PrefixedVatRegex.Replace(result, m => vault.TokenFor("PIVA", m.Value));
        result = CodiceFiscaleRegex.Replace(result, m => vault.TokenFor("CF", m.Value));
        result = RedactBareElevenDigits(result, vault);
        return RedactPhones(result, vault);
    }

    /// <summary>Puts the original values back in an answer; the model may have changed the case of a placeholder.</summary>
    /// <param name="text">The answer.</param>
    /// <param name="vault">The vault of the call.</param>
    /// <returns>The answer with the originals.</returns>
    public static string Rehydrate(string text, PiiRedactionVault vault)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(vault);
        return vault.IsEmpty ? text : PlaceholderRegex.Replace(text, m => vault.Original("[" + m.Groups["name"].Value + "]") ?? m.Value);
    }

    private static string RedactEntities(string text, PiiRedactionVault vault, IReadOnlyList<AiEntity> entities)
    {
        var clean = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var entity in entities)
        {
            var value = entity.Value.Trim();
            var type = entity.Type.ToUpperInvariant();
            if (value.Length > 0 && Array.IndexOf(EntityTypes, type) >= 0)
            {
                clean[value] = type;
            }
        }

        var result = text;
        foreach (var (value, type) in clean.OrderByDescending(pair => pair.Key.Length))
        {
            var pattern = new Regex(@"(?<![\p{L}\p{N}])" + Regex.Escape(value) + @"(?![\p{L}\p{N}])", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(MatchTimeoutMilliseconds));
            result = pattern.Replace(result, m => vault.TokenFor(type, m.Value));
        }

        return result;
    }

    private static string RedactIbans(string text, PiiRedactionVault vault)
    {
        // A candidate may swallow the words after the IBAN: only the characters of the IBAN are replaced and the scan goes on right
        // after them, so a second IBAN in the same sentence is found too.
        var builder = new StringBuilder(text.Length);
        var offset = 0;
        var regex = IbanCandidateRegex;
        while (offset < text.Length)
        {
            var match = regex.Match(text, offset);
            if (!match.Success)
            {
                break;
            }

            _ = builder.Append(text, offset, match.Index - offset);
            var length = IbanLength(match.Value);
            if (length is null)
            {
                _ = builder.Append(match.Value[0]);
                offset = match.Index + 1;
                continue;
            }

            _ = builder.Append(vault.TokenFor("IBAN", match.Value[..length.Value]));
            offset = match.Index + length.Value;
        }

        return builder.Append(text, offset, text.Length - offset).ToString();
    }

    private static int? IbanLength(string raw)
    {
        var expected = IbanLengths.TryGetValue(raw[..2].ToUpperInvariant(), out var known) ? known : (int?)null;
        var compact = new StringBuilder();
        int? end = null;
        for (var i = 0; i < raw.Length; i++)
        {
            if (raw[i] == ' ')
            {
                continue;
            }

            _ = compact.Append(raw[i]);
            if (expected is { } length && compact.Length == length)
            {
                end = i + 1;
                break;
            }
        }

        if (expected is null)
        {
            if (compact.Length is < 15 or > 34)
            {
                return null;
            }

            end = raw.Length;
        }

        return end is not null && IbanChecksumHolds(compact.ToString()) ? end : null;
    }

    private static bool IbanChecksumHolds(string iban)
    {
        var rearranged = (iban[4..] + iban[..4]).ToUpperInvariant();
        var remainder = 0;
        foreach (var character in rearranged)
        {
            var value = char.IsAsciiDigit(character) ? character - '0' : character - 55;
            if (value is < 0 or > 35)
            {
                return false;
            }

            remainder = int.Parse(remainder.ToString(CultureInfo.InvariantCulture) + value.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture) % 97;
        }

        return remainder == 1;
    }

    private static bool Ean13Holds(string digits)
    {
        if (digits.Length != 13)
        {
            return false;
        }

        var sum = 0;
        for (var i = 0; i < 12; i++)
        {
            sum += (digits[i] - '0') * (i % 2 == 0 ? 1 : 3);
        }

        return (10 - (sum % 10)) % 10 == digits[12] - '0';
    }

    private static bool ItalianVatChecksumHolds(string digits)
    {
        var sum = 0;
        for (var i = 0; i < 11; i++)
        {
            var digit = digits[i] - '0';
            if (i % 2 != 0)
            {
                digit *= 2;
                digit = digit > 9 ? digit - 9 : digit;
            }

            sum += digit;
        }

        return sum % 10 == 0;
    }

    private static string RedactBareElevenDigits(string text, PiiRedactionVault vault) =>
        ElevenDigitsRegex.Replace(text, m =>
        {
            var start = Math.Max(0, m.Index - 30);
            string? type = null;
            if (FiscalCodeLabelRegex.IsMatch(text[start..m.Index]))
            {
                type = "CF";
            }
            else if (ItalianVatChecksumHolds(m.Value))
            {
                type = "PIVA";
            }

            return type is null ? m.Value : vault.TokenFor(type, m.Value);
        });

    private static string RedactPhones(string text, PiiRedactionVault vault)
    {
        var result = InternationalPhoneRegex.Replace(text, m => vault.TokenFor("PHONE", m.Value));
        result = SwissPhoneRegex.Replace(result, m => vault.TokenFor("PHONE", m.Value));
        return ItalianPhoneRegex.Replace(result, m => vault.TokenFor("PHONE", m.Value));
    }
}
