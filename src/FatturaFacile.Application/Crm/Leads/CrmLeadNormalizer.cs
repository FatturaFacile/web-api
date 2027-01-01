// <copyright file="CrmLeadNormalizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>The comparable form of the identifiers of a lead.</summary>
public static class CrmLeadNormalizer
{
    private static readonly Dictionary<string, string> CallingCodes = new(StringComparer.Ordinal)
    {
        ["IT"] = "39",
        ["SM"] = "378",
        ["VA"] = "39",
        ["CH"] = "41",
        ["LI"] = "423",
        ["DE"] = "49",
        ["AT"] = "43",
        ["FR"] = "33",
        ["ES"] = "34",
        ["BE"] = "32",
        ["NL"] = "31",
        ["LU"] = "352",
        ["GB"] = "44",
        ["US"] = "1",
    };

    private static readonly HashSet<string> LegalSuffixes =
    [
        with(StringComparer.Ordinal),
        "spa", "srl", "srls", "sas", "snc", "sapa", "scarl", "scrl", "coop", "sagl", "ag", "gmbh", "sa", "sarl", "kg",
        "ohg", "gbr", "ug", "ltd", "limited", "llc", "inc", "corp", "co", "plc", "bv", "nv",
    ];

    /// <summary>Normalizes an email address.</summary>
    /// <param name="address">The address.</param>
    /// <returns>The trimmed lower case address, or null.</returns>
    public static string? Email(string? address) => string.IsNullOrWhiteSpace(address) ? null : address.Trim().ToLowerInvariant();

    /// <summary>Normalizes a phone number to E.164.</summary>
    /// <param name="number">The number.</param>
    /// <param name="country">The country of a number without prefix.</param>
    /// <returns>The number, or null when it cannot be normalized.</returns>
    public static string? Phone(string? number, string? country)
    {
        if (string.IsNullOrWhiteSpace(number))
        {
            return null;
        }

        var raw = number.Trim();
        var plus = raw is ['+', ..];
        var digits = new string([.. raw.Where(char.IsAsciiDigit)]);
        if (!plus && digits.StartsWith("00", StringComparison.Ordinal))
        {
            plus = true;
            digits = digits[2..];
        }

        if (plus)
        {
            return E164(digits);
        }

        var code = string.IsNullOrWhiteSpace(country) ? "IT" : country.Trim().ToUpperInvariant();
        if (!CallingCodes.TryGetValue(code, out var prefix))
        {
            return null;
        }

        if (LooksInternational(digits, code, prefix))
        {
            return E164(digits);
        }

        var keepsTrunkZero = CrmChoices.Allows(code, "IT", "SM", "VA");
        return E164(prefix + (!keepsTrunkZero && digits is ['0', ..] ? digits[1..] : digits));
    }

    /// <summary>Normalizes a VAT number.</summary>
    /// <param name="vatNumber">The number.</param>
    /// <returns>Letters and digits in upper case without the Swiss register suffix, or null.</returns>
    public static string? Vat(string? vatNumber)
    {
        if (string.IsNullOrWhiteSpace(vatNumber))
        {
            return null;
        }

        var value = new string([.. vatNumber.Where(char.IsAsciiLetterOrDigit)]).ToUpperInvariant();
        if (value.Length > 12 && value.StartsWith("CHE", StringComparison.Ordinal) && value[3..12].All(char.IsAsciiDigit) && CrmChoices.Allows(value[12..], "MWST", "TVA", "IVA"))
        {
            value = value[..12];
        }

        return value.Length == 0 ? null : value;
    }

    /// <summary>Gets the spellings a stored VAT number may have.</summary>
    /// <param name="vat">The number.</param>
    /// <returns>The spellings.</returns>
    public static IReadOnlyList<string> VatVariants(string? vat)
    {
        return Vat(vat) switch
        {
            null => [],
            { Length: 13 } value when value.StartsWith("IT", StringComparison.Ordinal) && value[2..].All(char.IsAsciiDigit) => [value, value[2..]],
            { Length: 11 } value when value.All(char.IsAsciiDigit) => [value, "IT" + value],
            { Length: 12 } value when value.StartsWith("CHE", StringComparison.Ordinal) => [value, value + "MWST", value + "TVA", value + "IVA"],
            { } value => [value],
        };
    }

    /// <summary>Normalizes a company name: no accents, punctuation or legal form.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The comparable name, or null.</returns>
    public static string? Company(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }

        var text = new StringBuilder();
        foreach (var character in name.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark || character == '.')
            {
                continue;
            }

            _ = text.Append(char.IsAsciiLetterOrDigit(character) ? char.ToLowerInvariant(character) : ' ');
        }

        var tokens = text.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
        while (tokens.Count > 1 && LegalSuffixes.Contains(tokens[^1]))
        {
            tokens.RemoveAt(tokens.Count - 1);
        }

        return tokens.Count == 0 ? null : string.Join(' ', tokens);
    }

    /// <summary>Compares two normalized company names.</summary>
    /// <param name="first">The first name.</param>
    /// <param name="second">The second name.</param>
    /// <returns>The edit distance and the similarity between 0 and 1.</returns>
    public static (int Distance, decimal Similarity) Compare(string first, string second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var previous = Enumerable.Range(0, second.Length + 1).ToArray();
        for (var i = 1; i <= first.Length; i++)
        {
            var current = new int[second.Length + 1];
            current[0] = i;
            for (var j = 1; j <= second.Length; j++)
            {
                var substitution = previous[j - 1] + (first[i - 1] == second[j - 1] ? 0 : 1);
                current[j] = Math.Min(substitution, Math.Min(previous[j], current[j - 1]) + 1);
            }

            previous = current;
        }

        var distance = previous[second.Length];
        var length = Math.Max(first.Length, second.Length);
        return (distance, length == 0 ? 1m : Math.Round(1m - ((decimal)distance / length), 4, MidpointRounding.AwayFromZero));
    }

    /// <summary>Refreshes the comparable identifiers stored on a lead.</summary>
    /// <param name="lead">The lead.</param>
    public static void Stamp(CrmLead lead)
    {
        ArgumentNullException.ThrowIfNull(lead);
        lead.Email = Email(lead.Email);
        lead.PhoneE164 = Phone(lead.Phone, lead.Country);
        lead.CompanyNormalized = Company(lead.CompanyName);
    }

    private static bool LooksInternational(string digits, string country, string prefix)
    {
        if (!digits.StartsWith(prefix, StringComparison.Ordinal))
        {
            return false;
        }

        var national = digits[prefix.Length..];
        return country switch
        {
            "IT" or "SM" or "VA" => digits.Length >= 11 && national.Length > 0 && national[0] is '0' or '3',
            "CH" => national.Length == 9 && national[0] != '0',
            _ => digits.Length >= 11 && national.Length > 0 && national[0] != '0',
        };
    }

    private static string? E164(string digits) =>
        digits.Length is < 8 or > 15 || digits is ['0', ..] ? null : "+" + digits;
}
