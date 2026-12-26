// <copyright file="WarehouseAccuracyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The accuracy of a warehouse.</summary>
public sealed record WarehouseAccuracyDto : AccuracyMetrics
{
    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; init; }

    /// <summary>Gets the name of the warehouse.</summary>
    public string? WarehouseName { get; init; }
}
