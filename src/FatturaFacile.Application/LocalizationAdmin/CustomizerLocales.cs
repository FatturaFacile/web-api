// <copyright file="CustomizerLocales.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The locales of the terminology customizer; "en-US" is accepted as an alias of "en".</summary>
public static class CustomizerLocales
{
    /// <summary>Gets the supported locale of a code.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The locale, or <see langword="null"/>.</returns>
    public static LocaleCode? Find(string? code)
    {
        var normalized = code?.Trim().Replace('_', '-');
        var alias = string.Equals(normalized, "en-US", StringComparison.OrdinalIgnoreCase) ? LocaleCode.English.Value : normalized;
        return LocaleCode.TryParse(alias, out var locale) ? locale : null;
    }
}
