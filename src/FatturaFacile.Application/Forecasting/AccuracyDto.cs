// <copyright file="AccuracyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The accuracy of the forecasts of closed periods.</summary>
public sealed record AccuracyDto
{
    /// <summary>Gets the overall accuracy.</summary>
    public AccuracyMetrics Global { get; init; } = new();

    /// <summary>Gets the accuracy by warehouse.</summary>
    public IReadOnlyList<WarehouseAccuracyDto> ByWarehouse { get; init; } = [];

    /// <summary>Gets the accuracy by product.</summary>
    public IReadOnlyList<SkuAccuracyDto> BySku { get; init; } = [];

    /// <summary>Gets the periods compared.</summary>
    public IReadOnlyList<PeriodAccuracyDto> Periods { get; init; } = [];
}
