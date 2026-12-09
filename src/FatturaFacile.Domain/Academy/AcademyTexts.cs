// <copyright file="AcademyTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Academy;

/// <summary>
/// Picks a text from a map keyed by locale and then by field, following the fallback chain of the requested locale.
/// </summary>
public static class AcademyTexts
{
    /// <summary>Picks the first non-empty text of the chain.</summary>
    /// <param name="translations">The texts by locale and field.</param>
    /// <param name="field">The field.</param>
    /// <param name="locale">The requested content locale.</param>
    /// <returns>The text, or an empty string.</returns>
    public static string Pick(IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> translations, string field, string locale)
    {
        ArgumentNullException.ThrowIfNull(translations);
        ArgumentNullException.ThrowIfNull(field);
        foreach (var candidate in AcademyLocales.FallbackChain(locale))
        {
            if (translations.TryGetValue(candidate, out var fields) && fields.TryGetValue(field, out var text) && !string.IsNullOrEmpty(text))
            {
                return text;
            }
        }

        return string.Empty;
    }
}
