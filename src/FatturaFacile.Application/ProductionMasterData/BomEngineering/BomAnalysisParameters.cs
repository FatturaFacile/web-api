// <copyright file="BomAnalysisParameters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ProductionMasterData.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>The query parameters of the BOM analyses.</summary>
public static class BomAnalysisParameters
{
    /// <summary>Parses a number.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The number, or <see langword="null"/>.</returns>
    public static decimal? Number(string? text) =>
        decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : null;

    /// <summary>Parses a date.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The date, or <see langword="null"/>.</returns>
    public static DateOnly? Date(string? text) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var value) ? value : null;

    /// <summary>Parses a flag.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The flag, or <see langword="null"/>.</returns>
    public static bool? Flag(string? text) => text switch
    {
        "1" or "true" => true,
        "0" or "false" => false,
        _ => null,
    };

    /// <summary>Checks a date parameter.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="text">The text.</param>
    public static void CheckDate(ICollection<ValidationFailure> failures, string? text)
    {
        if (!string.IsNullOrEmpty(text) && Date(text) is null)
        {
            MasterDataRules.Invalid(failures, "date");
        }
    }
}
