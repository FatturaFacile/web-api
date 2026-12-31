// <copyright file="OverrideModules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The module of a translation key.</summary>
public static class OverrideModules
{
    /// <summary>Gets the module of a key: its first segment, lower-cased.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The module.</returns>
    public static string Of(string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        var separator = key.IndexOf('.', StringComparison.Ordinal);
        return (separator > 0 ? key[..separator] : key).ToUpperInvariant().ToLower(System.Globalization.CultureInfo.InvariantCulture);
    }
}
