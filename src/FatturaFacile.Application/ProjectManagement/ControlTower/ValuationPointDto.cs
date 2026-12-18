// <copyright file="ValuationPointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>A point of the earned value S-curve of a project.</summary>
public sealed record ValuationPointDto
{
    /// <summary>Gets the valuation date.</summary>
    public DateOnly AsOfDate { get; init; }

    /// <summary>Gets the planned value.</summary>
    public decimal PvBcws { get; init; }

    /// <summary>Gets the earned value.</summary>
    public decimal EvBcwp { get; init; }

    /// <summary>Gets the actual cost.</summary>
    public decimal AcAcwp { get; init; }

    /// <summary>Gets the estimate at completion.</summary>
    public decimal Eac { get; init; }

    /// <summary>Gets the cost performance index.</summary>
    public decimal Cpi { get; init; }

    /// <summary>Gets the schedule performance index.</summary>
    public decimal Spi { get; init; }

    /// <summary>Gets the percentage of completion.</summary>
    public decimal PocPct { get; init; }
}
