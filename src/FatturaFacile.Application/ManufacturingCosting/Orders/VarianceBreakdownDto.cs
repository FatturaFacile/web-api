// <copyright file="VarianceBreakdownDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>The stored variances of an order or of a line.</summary>
public sealed record VarianceBreakdownDto
{
    /// <summary>Gets the row.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the order.</summary>
    public Guid ProductionOrderId { get; init; }

    /// <summary>Gets the scope.</summary>
    public string Scope { get; init; } = string.Empty;

    /// <summary>Gets the line.</summary>
    public string? LineReference { get; init; }

    /// <summary>Gets the label.</summary>
    public string? Label { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid? MfgItemId { get; init; }

    /// <summary>Gets the work center.</summary>
    public Guid? WorkCenterId { get; init; }

    /// <summary>Gets the department.</summary>
    public string? DepartmentCode { get; init; }

    /// <summary>Gets the settlement date.</summary>
    public DateOnly SettledOn { get; init; }

    /// <summary>Gets the standard cost.</summary>
    public decimal StandardCostForOutput { get; init; }

    /// <summary>Gets the actual cost.</summary>
    public decimal ActualCost { get; init; }

    /// <summary>Gets the material usage variance.</summary>
    public decimal MaterialUsageVariance { get; init; }

    /// <summary>Gets the material price variance.</summary>
    public decimal MaterialPriceVariance { get; init; }

    /// <summary>Gets the scrap yield variance.</summary>
    public decimal ScrapYieldVariance { get; init; }

    /// <summary>Gets the labor efficiency variance.</summary>
    public decimal LaborEfficiencyVariance { get; init; }

    /// <summary>Gets the labor rate variance.</summary>
    public decimal LaborRateVariance { get; init; }

    /// <summary>Gets the machine efficiency variance.</summary>
    public decimal MachineEfficiencyVariance { get; init; }

    /// <summary>Gets the machine rate variance.</summary>
    public decimal MachineRateVariance { get; init; }

    /// <summary>Gets the subcontracting variance.</summary>
    public decimal SubcontractingVariance { get; init; }

    /// <summary>Gets the overhead absorption variance.</summary>
    public decimal OverheadAbsorptionVariance { get; init; }

    /// <summary>Gets the total variance.</summary>
    public decimal TotalVariance { get; init; }
}
