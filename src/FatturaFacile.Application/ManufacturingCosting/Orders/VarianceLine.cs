// <copyright file="VarianceLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>The variances of one line, or their totals; a positive amount is unfavorable.</summary>
public sealed record VarianceLine
{
    /// <summary>Gets or sets the line key.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind: material, labor, machine, subcontracting or overhead.</summary>
    public string Kind { get; set; } = string.Empty;

    /// <summary>Gets or sets the label.</summary>
    public string? Label { get; set; }

    /// <summary>Gets or sets the item.</summary>
    public Guid? ItemId { get; set; }

    /// <summary>Gets or sets the work center.</summary>
    public Guid? WorkCenterId { get; set; }

    /// <summary>Gets or sets the department.</summary>
    public string? DepartmentCode { get; set; }

    /// <summary>Gets or sets the standard cost.</summary>
    public decimal StandardCost { get; set; }

    /// <summary>Gets or sets the actual cost.</summary>
    public decimal ActualCost { get; set; }

    /// <summary>Gets or sets the material usage variance.</summary>
    public decimal MaterialUsageVariance { get; set; }

    /// <summary>Gets or sets the material price variance.</summary>
    public decimal MaterialPriceVariance { get; set; }

    /// <summary>Gets or sets the scrap yield variance.</summary>
    public decimal ScrapYieldVariance { get; set; }

    /// <summary>Gets or sets the labor efficiency variance.</summary>
    public decimal LaborEfficiencyVariance { get; set; }

    /// <summary>Gets or sets the labor rate variance.</summary>
    public decimal LaborRateVariance { get; set; }

    /// <summary>Gets or sets the machine efficiency variance.</summary>
    public decimal MachineEfficiencyVariance { get; set; }

    /// <summary>Gets or sets the machine rate variance.</summary>
    public decimal MachineRateVariance { get; set; }

    /// <summary>Gets or sets the subcontracting variance.</summary>
    public decimal SubcontractingVariance { get; set; }

    /// <summary>Gets or sets the overhead absorption variance.</summary>
    public decimal OverheadAbsorptionVariance { get; set; }

    /// <summary>Gets the sum of the variances.</summary>
    public decimal TotalVariance => MaterialUsageVariance + MaterialPriceVariance + ScrapYieldVariance + LaborEfficiencyVariance + LaborRateVariance + MachineEfficiencyVariance + MachineRateVariance + SubcontractingVariance + OverheadAbsorptionVariance;
}
