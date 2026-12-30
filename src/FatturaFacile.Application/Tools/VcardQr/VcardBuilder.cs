// <copyright file="VcardBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;

namespace FatturaFacile.Application.Tools.VcardQr;

/// <summary>Builds the vCard 3.0 (RFC 2426) of a business card.</summary>
public static class VcardBuilder
{
    private const string FallbackFileName = "vcard";

    /// <summary>Builds the vCard.</summary>
    /// <param name="input">The card.</param>
    /// <returns>The vCard, or what is missing or wrong.</returns>
    public static VcardDto Build(VcardInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        var person = FullName(input);
        var company = Trimmed(input.Company);
        var email = Trimmed(input.Email);
        List<string> issues = [];
        if (person.Length == 0 && company.Length == 0)
        {
            issues.Add(VcardIssues.NameMissing);
        }

        if (email.Length > 0 && !ToolEmails.IsValid(email))
        {
            issues.Add(VcardIssues.EmailInvalid);
        }

        var vcard = issues.Count == 0 ? Write(input) : null;
        return new VcardDto(vcard, FileName(person.Length > 0 ? person : company), IsPrintable(input), issues);
    }

    /// <summary>Gets the first and last name.</summary>
    /// <param name="input">The card.</param>
    /// <returns>The full name, empty when no person is named.</returns>
    public static string FullName(VcardInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        return $"{Trimmed(input.FirstName)} {Trimmed(input.LastName)}".Trim();
    }

    /// <summary>Gets the website with its scheme.</summary>
    /// <param name="address">The address as entered.</param>
    /// <returns>The address, empty when none was entered.</returns>
    public static string Website(string? address)
    {
        var value = Trimmed(address);
        return value.Length == 0 || value.Contains("://", StringComparison.Ordinal) ? value : "https://" + value;
    }

    private static string Write(VcardInput input)
    {
        var person = FullName(input);
        var company = Trimmed(input.Company);
        List<string> lines =
        [
            "BEGIN:VCARD",
            "VERSION:3.0",
            $"N:{Escape(input.LastName)};{Escape(input.FirstName)};;;",
            $"FN:{Escape(person.Length > 0 ? person : company)}",
        ];
        Add(lines, "ORG:", company);
        Add(lines, "TITLE:", input.JobTitle);
        Add(lines, "TEL;TYPE=WORK,VOICE:", input.Phone);
        Add(lines, "TEL;TYPE=CELL:", input.Mobile);
        Add(lines, "EMAIL;TYPE=INTERNET,WORK:", input.Email);
        Add(lines, "URL:", Website(input.Website));
        AddAddress(lines, input);
        if (person.Length == 0)
        {
            lines.Add("X-ABShowAs:COMPANY");
        }

        lines.Add("END:VCARD");
        return string.Join("\r\n", lines);
    }

    private static void Add(List<string> lines, string property, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            lines.Add(property + Escape(value));
        }
    }

    private static void AddAddress(List<string> lines, VcardInput input)
    {
        if (string.IsNullOrWhiteSpace(input.Street) && string.IsNullOrWhiteSpace(input.City))
        {
            return;
        }

        var country = string.IsNullOrWhiteSpace(input.CountryName) ? input.Country : input.CountryName;
        lines.Add($"ADR;TYPE=WORK:;;{Escape(input.Street)};{Escape(input.City)};;{Escape(input.PostalCode)};{Escape(country)}");
    }

    private static string Escape(string? value) => Trimmed(value)
        .Replace("\\", "\\\\", StringComparison.Ordinal)
        .ReplaceLineEndings("\\n")
        .Replace(",", "\\,", StringComparison.Ordinal)
        .Replace(";", "\\;", StringComparison.Ordinal);

    private static bool IsPrintable(VcardInput input) => new[]
    {
        input.FirstName, input.LastName, input.JobTitle, input.Company, input.Street, input.PostalCode, input.City,
        input.Phone, input.Mobile, input.Email, input.Website,
    }.All(value => ToolLatinText.Transliterate(value) is not null);

    private static string FileName(string name)
    {
        var slug = new StringBuilder(name.Length);
        foreach (var character in name)
        {
            if (char.IsLetterOrDigit(character) || character is '.' or '_')
            {
                _ = slug.Append(character);
            }
            else if (slug.Length > 0 && slug[^1] != '-')
            {
                _ = slug.Append('-');
            }
        }

        var result = slug.ToString().Trim('-', '.');
        return result.Length == 0 ? FallbackFileName : result;
    }

    private static string Trimmed(string? value) => (value ?? string.Empty).Trim();
}
