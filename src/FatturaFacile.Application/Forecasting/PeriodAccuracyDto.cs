// <copyright file="PeriodAccuracyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The forecast and the sales of a closed period.</summary>
public sealed record PeriodAccuracyDto
{
    /// <summary>Gets the product.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; init; }

    /// <summary>Gets the first day.</summary>
    public string PeriodStart { get; init; } = string.Empty;

    /// <summary>Gets the last day.</summary>
    public string PeriodEnd { get; init; } = string.Empty;

    /// <summary>Gets the forecast quantity.</summary>
    public decimal ForecastQty { get; init; }

    /// <summary>Gets the quantity sold.</summary>
    public decimal ActualQty { get; init; }
}
