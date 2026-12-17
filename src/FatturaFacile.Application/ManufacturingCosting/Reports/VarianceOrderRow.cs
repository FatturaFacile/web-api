// <copyright file="VarianceOrderRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>A settled order of the analysis.</summary>
public sealed record VarianceOrderRow
{
    /// <summary>Gets the order.</summary>
    public Guid ProductionOrderId { get; init; }

    /// <summary>Gets the number.</summary>
    public string? OrderNumber { get; init; }

    /// <summary>Gets the item.</summary>
    public Guid? MfgItemId { get; init; }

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
