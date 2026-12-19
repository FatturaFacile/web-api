// <copyright file="PrintRecipientLocale.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PrintDesigner;

/// <summary>
/// The language of a printed document: the one of the recipient's master record (customer or supplier), then the one the document stores, then the
/// default of the recipient's country. The language of the logged-in operator is never consulted.
/// </summary>
public static class PrintRecipientLocale
{
    private static readonly string[] Supported = ["it", "de", "fr", "en"];

    /// <summary>Resolves the language of a document.</summary>
    /// <param name="contactLanguage">The language of the recipient.</param>
    /// <param name="documentLocale">The language the document stores.</param>
    /// <param name="country">The country of the recipient.</param>
    /// <returns>The language: it, de, fr or en.</returns>
    public static string Resolve(string? contactLanguage, string? documentLocale, string? country) =>
        Normalise(contactLanguage) ?? Normalise(documentLocale) ?? ForCountry(country);

    /// <summary>Normalises a language: de-CH, DE_ch or de become de.</summary>
    /// <param name="language">The language.</param>
    /// <returns>The supported language, or <see langword="null"/>.</returns>
    public static string? Normalise(string? language)
    {
        if (string.IsNullOrWhiteSpace(language))
        {
            return null;
        }

        var trimmed = language.Trim();
        var shortCode = (trimmed.Length > 2 ? trimmed[..2] : trimmed).ToLowerInvariant();
        return Supported.Contains(shortCode, StringComparer.Ordinal) ? shortCode : null;
    }

    private static string ForCountry(string? country) => (country ?? string.Empty).ToUpperInvariant() switch
    {
        "DE" or "AT" or "LI" => "de",
        "FR" or "MC" or "BE" or "LU" => "fr",
        "GB" or "IE" or "US" => "en",
        _ => "it",
    };
}
