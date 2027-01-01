// <copyright file="CatalogFormatDetector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SupplierCatalogs;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>Guesses the format of a price list from its first lines.</summary>
public static class CatalogFormatDetector
{
    /// <summary>Runs the detect operation.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The result of the detect operation.</returns>
    public static string Detect(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var head = text.Length > 65536 ? text[..65536] : text;
        head = head.TrimStart();
        if (head is ['<', ..])
        {
            return Markup(head);
        }

        var lines = CatalogTextReader.Lines(head);
        var first = lines.Count > 0 ? lines[0] : string.Empty;
        if (first.StartsWith("V;", StringComparison.Ordinal) || first.StartsWith("V ", StringComparison.Ordinal) || first.StartsWith("A;N;", StringComparison.Ordinal))
        {
            return first.StartsWith("V;050", StringComparison.Ordinal) ? CatalogVocabulary.FormatDatanorm5 : CatalogVocabulary.FormatDatanorm4;
        }

        if (first.Contains("famiglia", StringComparison.OrdinalIgnoreCase) && first.Contains("sconto", StringComparison.OrdinalIgnoreCase))
        {
            return CatalogVocabulary.FormatMetelDiscount;
        }

        if (first.Contains("rabattgruppe", StringComparison.OrdinalIgnoreCase) || first.Contains("preiseinheit", StringComparison.OrdinalIgnoreCase))
        {
            return CatalogVocabulary.FormatEldas;
        }

        var delimited = CatalogTextReader.Delimiter(first, 1) is not null;
        return !delimited && first.Length >= 60 && first.Any(char.IsAsciiDigit) ? CatalogVocabulary.FormatMetel : CatalogVocabulary.FormatCsv;
    }

    private static string Markup(string head)
    {
        return head switch
        {
            _ when head.Contains("ELDAS", StringComparison.OrdinalIgnoreCase) => CatalogVocabulary.FormatEldas,
            _ when head.Contains("2005", StringComparison.Ordinal) && head.Contains("BMECAT", StringComparison.OrdinalIgnoreCase) => CatalogVocabulary.FormatBmeCat2005,
            _ => CatalogVocabulary.FormatBmeCat12,
        };
    }
}
