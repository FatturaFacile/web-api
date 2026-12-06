// <copyright file="TaricMeasureInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Catalog.CustomsTaric;

/// <summary>
/// A measure of a save request ("measures.*").
/// </summary>
/// <param name="Type">The measure type (required, at most 60 characters).</param>
/// <param name="GeographicalArea">The geographical area (at most 20 characters).</param>
/// <param name="RatePercent">The duty rate in percent (0 to 1000).</param>
/// <param name="ValidFrom">The first day of validity.</param>
/// <param name="ValidTo">The last day of validity.</param>
/// <param name="LegalBase">The legal base (at most 120 characters).</param>
public sealed record TaricMeasureInput(
    string? Type,
    string? GeographicalArea,
    decimal? RatePercent,
    DateOnly? ValidFrom,
    DateOnly? ValidTo,
    string? LegalBase);
