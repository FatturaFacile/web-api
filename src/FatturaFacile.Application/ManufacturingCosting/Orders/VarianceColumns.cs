// <copyright file="VarianceColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ManufacturingCosting;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>The variance columns and their mapping to the stored rows.</summary>
public static class VarianceColumns
{
    /// <summary>The columns, summed into the total variance.</summary>
    public static readonly IReadOnlyList<VarianceColumn> All =
    [
        new("material_usage_variance", line => line.MaterialUsageVariance, (line, value) => line.MaterialUsageVariance = value),
        new("material_price_variance", line => line.MaterialPriceVariance, (line, value) => line.MaterialPriceVariance = value),
        new("scrap_yield_variance", line => line.ScrapYieldVariance, (line, value) => line.ScrapYieldVariance = value),
        new("labor_efficiency_variance", line => line.LaborEfficiencyVariance, (line, value) => line.LaborEfficiencyVariance = value),
        new("labor_rate_variance", line => line.LaborRateVariance, (line, value) => line.LaborRateVariance = value),
        new("machine_efficiency_variance", line => line.MachineEfficiencyVariance, (line, value) => line.MachineEfficiencyVariance = value),
        new("machine_rate_variance", line => line.MachineRateVariance, (line, value) => line.MachineRateVariance = value),
        new("subcontracting_variance", line => line.SubcontractingVariance, (line, value) => line.SubcontractingVariance = value),
        new("overhead_absorption_variance", line => line.OverheadAbsorptionVariance, (line, value) => line.OverheadAbsorptionVariance = value),
    ];

    /// <summary>Reads a stored row.</summary>
    /// <param name="row">The row.</param>
    /// <returns>The line.</returns>
    public static VarianceLine ToLine(ProductionCostVarianceBreakdown row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new()
        {
            Key = row.LineReference ?? string.Empty,
            Label = row.Label,
            ItemId = row.MfgItemId,
            WorkCenterId = row.WorkCenterId,
            DepartmentCode = row.DepartmentCode,
            StandardCost = row.StandardCostForOutput,
            ActualCost = row.ActualCost,
            MaterialUsageVariance = row.MaterialUsageVariance,
            MaterialPriceVariance = row.MaterialPriceVariance,
            ScrapYieldVariance = row.ScrapYieldVariance,
            LaborEfficiencyVariance = row.LaborEfficiencyVariance,
            LaborRateVariance = row.LaborRateVariance,
            MachineEfficiencyVariance = row.MachineEfficiencyVariance,
            MachineRateVariance = row.MachineRateVariance,
            SubcontractingVariance = row.SubcontractingVariance,
            OverheadAbsorptionVariance = row.OverheadAbsorptionVariance,
        };
    }

    /// <summary>Copies the figures of a line on a row.</summary>
    /// <param name="line">The line.</param>
    /// <param name="row">The row.</param>
    public static void CopyFigures(VarianceLine line, ProductionCostVarianceBreakdown row)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(row);
        row.MaterialUsageVariance = line.MaterialUsageVariance;
        row.MaterialPriceVariance = line.MaterialPriceVariance;
        row.ScrapYieldVariance = line.ScrapYieldVariance;
        row.LaborEfficiencyVariance = line.LaborEfficiencyVariance;
        row.LaborRateVariance = line.LaborRateVariance;
        row.MachineEfficiencyVariance = line.MachineEfficiencyVariance;
        row.MachineRateVariance = line.MachineRateVariance;
        row.SubcontractingVariance = line.SubcontractingVariance;
        row.OverheadAbsorptionVariance = line.OverheadAbsorptionVariance;
        row.TotalVariance = LedgerContractAmount(line.TotalVariance);
    }

    private static decimal LedgerContractAmount(decimal value) => Common.LedgerContract.Amount(value);
}
