// <copyright file="LetterLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Tools.Documents;

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>The words printed on a letter, in the language of the letter.</summary>
/// <param name="Title">"Letter".</param>
/// <param name="Months">The names of the twelve months separated by "|".</param>
/// <param name="LongDate">The written date, with ":day", ":month" and ":year".</param>
/// <param name="Page">"Page :page of :pages".</param>
public sealed record LetterLabels(string Title, string Months, string LongDate, string Page)
{
    private const string Prefix = "TOOLS.DOCUMENT.PDF_";
    private const int MonthsInYear = 12;

    /// <summary>Gets the words.</summary>
    /// <param name="texts">The translated labels.</param>
    /// <param name="language">The language of the letter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The words.</returns>
    public static Task<LetterLabels> LoadAsync(ToolTexts texts, string? language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(texts);
        return LoadCoreAsync(texts, language, cancellationToken);
    }

    /// <summary>Writes a date in words, as "28 December 2026"; French says "1er" for the first day.</summary>
    /// <param name="date">The date.</param>
    /// <param name="language">The language of the letter.</param>
    /// <returns>The text.</returns>
    public string Day(DateOnly date, string? language)
    {
        var months = Months.Split('|');
        var month = months.Length == MonthsInYear ? months[date.Month - 1] : date.Month.ToString(CultureInfo.InvariantCulture);
        var day = date.Day.ToString(CultureInfo.InvariantCulture);
        if (date.Day == 1 && string.Equals(language, "fr", StringComparison.Ordinal))
        {
            day += "er";
        }

        return LongDate
            .Replace(":day", day, StringComparison.Ordinal)
            .Replace(":month", month, StringComparison.Ordinal)
            .Replace(":year", date.Year.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal);
    }

    private static async Task<LetterLabels> LoadCoreAsync(ToolTexts texts, string? language, CancellationToken cancellationToken)
    {
        var locale = ToolDocumentLanguages.LocaleOf(language);
        async Task<string> Label(string key) =>
            ToolPdfText.Clean(await texts.GetAsync(Prefix + key, locale, cancellationToken).ConfigureAwait(false));

        return new LetterLabels(
            await Label("LETTER").ConfigureAwait(false),
            await Label("MONTHS").ConfigureAwait(false),
            await Label("LONG_DATE").ConfigureAwait(false),
            await Label("PAGE").ConfigureAwait(false));
    }
}
