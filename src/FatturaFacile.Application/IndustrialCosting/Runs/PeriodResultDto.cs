// <copyright file="PeriodResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>The result of a cost center in a run.</summary>
public sealed record PeriodResultDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the run.</summary>
    public Guid RunId { get; init; }

    /// <summary>Gets the center.</summary>
    public Guid CostCenterId { get; init; }

    /// <summary>Gets the primary fixed costs.</summary>
    public decimal PrimaryFixedCosts { get; init; }

    /// <summary>Gets the primary variable costs.</summary>
    public decimal PrimaryVariableCosts { get; init; }

    /// <summary>Gets the imputed costs.</summary>
    public decimal KalkulatorischeCosts { get; init; }

    /// <summary>Gets the received costs.</summary>
    public decimal SecondaryReceivedCosts { get; init; }

    /// <summary>Gets the passed costs.</summary>
    public decimal SecondaryCededCosts { get; init; }

    /// <summary>Gets the cost left on the center.</summary>
    public decimal TotalAllocatedCost { get; init; }

    /// <summary>Gets the actual hours.</summary>
    public decimal ActualHours { get; init; }

    /// <summary>Gets the standard hours allowed.</summary>
    public decimal StandardHoursAllowed { get; init; }

    /// <summary>Gets the normal capacity.</summary>
    public decimal CapacityNormalHours { get; init; }

    /// <summary>Gets the actual rate.</summary>
    public decimal ActualHourlyRate { get; init; }

    /// <summary>Gets the standard rate.</summary>
    public decimal StandardHourlyRate { get; init; }

    /// <summary>Gets the spending variance.</summary>
    public decimal PriceVariance { get; init; }

    /// <summary>Gets the efficiency variance.</summary>
    public decimal EfficiencyVariance { get; init; }

    /// <summary>Gets the idle capacity variance.</summary>
    public decimal VolumeAbsorptionVariance { get; init; }

    /// <summary>Gets the center.</summary>
    public RunCostCenterDto? CostCenter { get; init; }
}
