// <copyright file="PrintTemplateResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomFields;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Chooses the template of a document.</summary>
public static class PrintTemplateResolver
{
    /// <summary>
    /// Picks the best of the active templates of one document type: brand counts 4, product line 2, language 1, the
    /// default flag half a point and an own template a quarter. A template restricted to another language, brand or
    /// product line is not eligible, and one that matches nothing needs the default flag.
    /// </summary>
    /// <param name="candidates">The active templates of the document type.</param>
    /// <param name="language">The language of the document.</param>
    /// <param name="brand">The brand, if any.</param>
    /// <param name="productLine">The product line, if any.</param>
    /// <returns>The template, or <see langword="null"/>.</returns>
    public static CustomPrintTemplate? Resolve(IEnumerable<CustomPrintTemplate> candidates, string? language, string? brand, string? productLine)
    {
        ArgumentNullException.ThrowIfNull(candidates);
        return candidates
            .Select(t => (Template: t, Score: Score(t, language, brand, productLine)))
            .Where(c => c.Score is > 0)
            .OrderByDescending(c => c.Score)
            .ThenBy(c => c.Template.Code, StringComparer.Ordinal)
            .Select(c => c.Template)
            .FirstOrDefault();
    }

    private static double? Score(CustomPrintTemplate template, string? language, string? brand, string? productLine)
    {
        var score = 0d;
        foreach (var (trait, wanted, weight) in new[] { (template.Brand, brand, 4d), (template.ProductLine, productLine, 2d), (template.Language, language, 1d) })
        {
            if (string.IsNullOrEmpty(trait))
            {
                continue;
            }

            if (!string.Equals(trait, wanted, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            score += weight;
        }

        if (template.IsDefault)
        {
            score += 0.5d;
        }

        return score > 0d && !template.IsSystem ? score + 0.25d : score;
    }
}
