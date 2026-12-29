// <copyright file="CertifiedMailPaging.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Api.CertifiedMail;

/// <summary>
/// Lenient reading of the page of the lists.
/// </summary>
public static class CertifiedMailPaging
{
    /// <summary>The page, from 1.</summary>
    /// <param name="value">The query value.</param>
    /// <returns>The page.</returns>
    public static int Page(string? value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var page) ? Math.Clamp(page, 1, 1_000_000) : 1;

    /// <summary>The page size: 25 by default, at most 100.</summary>
    /// <param name="value">The query value.</param>
    /// <returns>The page size.</returns>
    public static int PerPage(string? value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var size) ? Math.Clamp(size, 1, 100) : 25;
}
