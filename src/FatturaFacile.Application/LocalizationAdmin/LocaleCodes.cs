// <copyright file="LocaleCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The supported locale codes.</summary>
public static class LocaleCodes
{
    /// <summary>Gets whether a code is exactly one of the supported locales.</summary>
    /// <param name="code">The code.</param>
    /// <returns><see langword="true"/> when supported.</returns>
    public static bool IsSupported(string? code) => LocaleCode.Supported.Any(l => string.Equals(l.Value, code, StringComparison.Ordinal));

    /// <summary>Gets the supported locale of a code already validated.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The locale.</returns>
    public static LocaleCode Get(string code) => LocaleCode.Supported.First(l => string.Equals(l.Value, code, StringComparison.Ordinal));
}
