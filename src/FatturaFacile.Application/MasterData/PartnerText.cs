// <copyright file="PartnerText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;

namespace FatturaFacile.Application.MasterData;

/// <summary>Normalizes and compares the texts of partners.</summary>
public static class PartnerText
{
    private static readonly HashSet<string> LegalSuffixes = new(
        ["sa", "ag", "sagl", "gmbh", "srl", "srls", "spa", "snc", "sas", "sarl", "ltd", "inc", "sro", "bv"],
        StringComparer.Ordinal);

    private static readonly HashSet<string> SharedDomains = new(
        ["gmail.com", "hotmail.com", "outlook.com", "yahoo.com", "libero.it", "bluewin.ch", "icloud.com", "live.com", "gmx.ch", "gmx.de"],
        StringComparer.Ordinal);

    /// <summary>Lower case words without accents, punctuation and legal suffixes.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The normalized name.</returns>
    public static string NormalizeName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return string.Empty;
        }

        var builder = new StringBuilder(name.Length);
        foreach (var c in name.Normalize(NormalizationForm.FormD))
        {
            if (char.IsLetterOrDigit(c))
            {
                _ = builder.Append(char.ToLowerInvariant(c));
            }
            else if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && c != '.')
            {
                _ = builder.Append(' ');
            }
        }

        var words = builder.ToString().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var kept = words.Where(w => !LegalSuffixes.Contains(w)).ToArray();
        return string.Join(' ', kept.Length > 0 ? kept : words);
    }

    /// <summary>The trigrams of a normalized name.</summary>
    /// <param name="normalized">The normalized name.</param>
    /// <returns>The trigrams.</returns>
    public static IReadOnlySet<string> Trigrams(string normalized)
    {
        ArgumentNullException.ThrowIfNull(normalized);
        var result = new HashSet<string>(StringComparer.Ordinal);
        if (normalized.Length == 0)
        {
            return result;
        }

        var padded = "  " + normalized + " ";
        for (var i = 0; i + 3 <= padded.Length; i++)
        {
            _ = result.Add(padded.Substring(i, 3));
        }

        return result;
    }

    /// <summary>The Dice similarity of two trigram sets, 0 to 1.</summary>
    /// <param name="first">The first set.</param>
    /// <param name="second">The second set.</param>
    /// <returns>The similarity.</returns>
    public static double Similarity(IReadOnlySet<string> first, IReadOnlySet<string> second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        return first.Count == 0 || second.Count == 0 ? 0d : 2d * first.Count(second.Contains) / (first.Count + second.Count);
    }

    /// <summary>A Soundex code of every word, order independent.</summary>
    /// <param name="normalized">The normalized name.</param>
    /// <returns>The code, empty without letters.</returns>
    public static string Phonetic(string normalized)
    {
        ArgumentNullException.ThrowIfNull(normalized);
        return string.Join(' ', normalized.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(Soundex).Where(c => c.Length > 0).Order(StringComparer.Ordinal));
    }

    /// <summary>The digits of a phone number, without international prefix.</summary>
    /// <param name="phone">The phone.</param>
    /// <returns>The last nine digits, or null if too short.</returns>
    public static string? PhoneKey(string? phone)
    {
        var digits = new string([.. (phone ?? string.Empty).Where(char.IsAsciiDigit)]);
        var significant = digits.Length > 9 ? digits[^9..] : digits.TrimStart('0');
        return digits.Length < 7 ? null : significant;
    }

    /// <summary>The domain of an email address, unless it is a public mail provider.</summary>
    /// <param name="email">The email.</param>
    /// <returns>The domain, or null.</returns>
    public static string? CompanyDomain(string? email)
    {
        var at = email is null ? -1 : email.AsSpan().LastIndexOf('@');
        if (at < 0)
        {
            return null;
        }

        var domain = email![(at + 1)..].Trim().ToLowerInvariant();
        return domain.Length == 0 || SharedDomains.Contains(domain) ? null : domain;
    }

    /// <summary>Hides the middle of a bank account.</summary>
    /// <param name="iban">The account.</param>
    /// <returns>The masked account.</returns>
    public static string? MaskIban(string? iban)
    {
        var masked = iban is { Length: > 8 } ? $"{iban[..4]}****{iban[^4..]}" : "****";
        return string.IsNullOrWhiteSpace(iban) ? null : masked;
    }

    private static string Soundex(string word)
    {
        const string Codes = "01230120022455012623010202";
        var letters = word.Where(char.IsAsciiLetterLower).ToArray();
        if (letters.Length == 0)
        {
            return string.Empty;
        }

        var builder = new StringBuilder().Append(letters[0]);
        var previous = Codes[letters[0] - 'a'];
        foreach (var letter in letters.Skip(1))
        {
            var code = Codes[letter - 'a'];
            if (code != '0' && code != previous && builder.Length < 4)
            {
                _ = builder.Append(code);
            }

            previous = code;
        }

        return builder.ToString().PadRight(4, '0');
    }
}
