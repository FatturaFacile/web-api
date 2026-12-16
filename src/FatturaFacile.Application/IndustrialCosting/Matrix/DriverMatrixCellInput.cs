// <copyright file="DriverMatrixCellInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Matrix;

/// <summary>A cell to save; without volume and percentage it is removed.</summary>
public sealed record DriverMatrixCellInput
{
    /// <summary>Gets the supplying center.</summary>
    public Optional<Guid?> SourceCostCenterId { get; init; }

    /// <summary>Gets the receiving center.</summary>
    public Optional<Guid?> TargetCostCenterId { get; init; }

    /// <summary>Gets the driver.</summary>
    public Optional<Guid?> DriverId { get; init; }

    /// <summary>Gets the volume.</summary>
    public Optional<decimal?> DriverQuantity { get; init; }

    /// <summary>Gets the percentage.</summary>
    public Optional<decimal?> AllocationPercentage { get; init; }

    /// <summary>Gets a value indicating whether the cell is an override.</summary>
    public Optional<bool?> IsOverride { get; init; }
}
