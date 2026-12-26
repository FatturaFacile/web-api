// <copyright file="BulkTextFormat.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The stored text form of typed values.</summary>
public static class BulkTextFormat
{
    /// <summary>Writes a number.</summary>
    /// <param name="value">The number.</param>
    /// <returns>The text.</returns>
    public static string? Number(decimal? value) => value?.ToString("0.############", CultureInfo.InvariantCulture);

    /// <summary>Writes a date.</summary>
    /// <param name="value">The date.</param>
    /// <returns>The text.</returns>
    public static string? Date(DateOnly? value) => value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
}
