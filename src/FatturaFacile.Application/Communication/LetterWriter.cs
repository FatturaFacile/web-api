// <copyright file="LetterWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Ledger.Export;

namespace FatturaFacile.Application.Communication;

/// <summary>Writes a plain letter: company, date, recipient, subject and wrapped text.</summary>
public static class LetterWriter
{
    private const int LineLength = 90;

    private const int MaxFileNameLength = 80;

    private const string DefaultName = "letter";

    /// <summary>Writes the letter.</summary>
    /// <param name="company">The sending company.</param>
    /// <param name="date">The date.</param>
    /// <param name="recipient">The recipient.</param>
    /// <param name="subject">The subject.</param>
    /// <param name="body">The text.</param>
    /// <returns>The letter.</returns>
    public static LetterPdf Write(string company, DateOnly date, string? recipient, string? subject, string body)
    {
        ArgumentNullException.ThrowIfNull(company);
        ArgumentNullException.ThrowIfNull(body);
        List<string> lines = [date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), string.Empty];
        if (!string.IsNullOrWhiteSpace(recipient))
        {
            lines.AddRange([recipient, string.Empty]);
        }

        if (!string.IsNullOrWhiteSpace(subject))
        {
            lines.AddRange([.. Wrap(subject), string.Empty]);
        }

        lines.AddRange(body.ReplaceLineEndings("\n").Split('\n').SelectMany(Wrap));
        return new LetterPdf(SimplePdfWriter.Write(Printable(company), [.. lines.Select(Printable)]), Slug(subject) + ".pdf");
    }

    /// <summary>The writer knows Latin-1 only: the usual typographic characters get a plain equivalent.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The printable text.</returns>
    private static string Printable(string text) => text
        .Replace("€", "EUR", StringComparison.Ordinal)
        .Replace('‘', '\'')
        .Replace('’', '\'')
        .Replace('“', '"')
        .Replace('”', '"')
        .Replace('–', '-')
        .Replace('—', '-');

    private static IEnumerable<string> Wrap(string paragraph)
    {
        var rest = paragraph;
        while (rest.Length > LineLength)
        {
            var space = rest.AsSpan(0, LineLength + 1).LastIndexOf(' ');
            var cut = space > 0 ? space : LineLength;
            yield return rest[..cut];
            rest = rest[cut..].TrimStart(' ');
        }

        yield return rest;
    }

    private static string Slug(string? subject)
    {
        StringBuilder slug = new();
        foreach (var character in (subject ?? string.Empty).Normalize(NormalizationForm.FormD))
        {
            if (char.IsAsciiLetterOrDigit(character))
            {
                _ = slug.Append(char.ToLowerInvariant(character));
            }
            else if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark && slug.Length > 0 && slug[^1] != '-')
            {
                _ = slug.Append('-');
            }
        }

        var name = slug.ToString().Trim('-');
        name = name.Length > MaxFileNameLength ? name[..MaxFileNameLength].TrimEnd('-') : name;
        return name.Length == 0 ? DefaultName : name;
    }
}
