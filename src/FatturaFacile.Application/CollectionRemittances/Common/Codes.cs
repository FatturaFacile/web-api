// <copyright file="Codes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Common;

/// <summary>Comparisons of the string codes of the collections.</summary>
public static class Codes
{
    /// <summary>Tells whether a code is one of the given ones (ordinal).</summary>
    /// <param name="value">The code.</param>
    /// <param name="codes">The accepted codes.</param>
    /// <returns>Whether it is.</returns>
    public static bool IsAnyOf(this string? value, params ReadOnlySpan<string?> codes) => codes.Contains(value);
}
