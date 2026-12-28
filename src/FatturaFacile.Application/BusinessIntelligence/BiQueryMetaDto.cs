// <copyright file="BiQueryMetaDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Semantic;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>How a result was cut.</summary>
/// <param name="Dataset">The dataset key.</param>
/// <param name="Truncated">Whether rows were left out.</param>
/// <param name="RowCount">The number of rows returned.</param>
/// <param name="RowLimit">The most rows returned.</param>
/// <param name="Period">The period, if any.</param>
/// <param name="ComparisonPeriod">The period compared with, if any.</param>
public sealed record BiQueryMetaDto(
    string Dataset,
    bool Truncated,
    int RowCount,
    int RowLimit,
    PeriodWindow? Period,
    PeriodWindow? ComparisonPeriod);
