// <copyright file="DemandForecastDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>A demand forecast.</summary>
public sealed record DemandForecastDto
{
    /// <summary>Gets the forecast.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid MfgItemId { get; init; }

    /// <summary>Gets the date.</summary>
    public DateOnly ForecastDate { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal Quantity { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime CreatedAt { get; init; }
}
