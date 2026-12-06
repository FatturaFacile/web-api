// <copyright file="TaricMeasure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Catalog;

/// <summary>
/// A tariff measure attached to a customs code (a duty, quota or restriction for a geographical area).
/// </summary>
/// <param name="Type">The measure type (at most 60 characters).</param>
/// <param name="GeographicalArea">The geographical area (at most 20 characters), when any.</param>
/// <param name="RatePercent">The duty rate in percent (0 to 1000), when any.</param>
/// <param name="ValidFrom">The first day of validity, when any.</param>
/// <param name="ValidTo">The last day of validity, when any.</param>
/// <param name="LegalBase">The legal base (at most 120 characters), when any.</param>
public sealed record TaricMeasure(
    string Type,
    string? GeographicalArea = null,
    decimal? RatePercent = null,
    DateOnly? ValidFrom = null,
    DateOnly? ValidTo = null,
    string? LegalBase = null);
