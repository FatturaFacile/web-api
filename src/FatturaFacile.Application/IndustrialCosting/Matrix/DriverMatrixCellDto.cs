// <copyright file="DriverMatrixCellDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Matrix;

/// <summary>A cell of the driver matrix.</summary>
public sealed record DriverMatrixCellDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the year.</summary>
    public int PeriodYear { get; init; }

    /// <summary>Gets the month.</summary>
    public int PeriodMonth { get; init; }

    /// <summary>Gets the supplying center.</summary>
    public Guid SourceCostCenterId { get; init; }

    /// <summary>Gets the receiving center.</summary>
    public Guid TargetCostCenterId { get; init; }

    /// <summary>Gets the driver.</summary>
    public Guid? DriverId { get; init; }

    /// <summary>Gets the volume.</summary>
    public decimal DriverQuantity { get; init; }

    /// <summary>Gets the percentage.</summary>
    public decimal? AllocationPercentage { get; init; }

    /// <summary>Gets a value indicating whether the cell was set by hand.</summary>
    public bool IsOverride { get; init; }
}
