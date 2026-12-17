// <copyright file="VarianceCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ManufacturingCosting.Common;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Decomposes the difference between the actual and the flexed standard cost of an order: material usage, price and scrap, labor and
/// machine efficiency and rate, subcontracting and overhead absorption. Standard plus variances equals actual to the cent: the rounding residue
/// goes to the first material usage, or to the overhead absorption when there is no material line.</summary>
public static class VarianceCalculator
{
    /// <summary>Decomposes an order.</summary>
    /// <param name="inputs">The lines.</param>
    /// <param name="expectedTotalVariance">The total variance of the order figures.</param>
    /// <returns>The decomposed rows.</returns>
    public static IReadOnlyList<VarianceLine> Decompose(VarianceInputs inputs, decimal expectedTotalVariance)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        List<VarianceLine> lines =
        [
            .. inputs.Materials.Select(Material),
            .. inputs.Labor.Select(operation => Time(operation, "labor")),
            .. inputs.Machines.Select(operation => Time(operation, "machine")),
        ];
        var subcontracting = Fixed("subcontracting", inputs.StandardSubcontracting, inputs.ActualSubcontracting);
        subcontracting.SubcontractingVariance = subcontracting.ActualCost - subcontracting.StandardCost;
        var overhead = Fixed("overhead", inputs.StandardOverhead, inputs.AppliedOverhead);
        overhead.OverheadAbsorptionVariance = overhead.ActualCost - overhead.StandardCost;
        lines.Add(subcontracting);
        lines.Add(overhead);

        var residue = Round(expectedTotalVariance) - Total(lines).TotalVariance;
        if (residue != 0m)
        {
            var material = lines.Find(line => string.Equals(line.Kind, "material", StringComparison.Ordinal));
            if (material is null)
            {
                overhead.OverheadAbsorptionVariance += residue;
            }
            else
            {
                material.MaterialUsageVariance += residue;
            }
        }

        return lines;
    }

    /// <summary>Sums lines.</summary>
    /// <param name="lines">The rows to sum.</param>
    /// <returns>The totals.</returns>
    public static VarianceLine Total(IEnumerable<VarianceLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        var total = new VarianceLine { Key = "total", Kind = "total" };
        foreach (var line in lines)
        {
            total.StandardCost += line.StandardCost;
            total.ActualCost += line.ActualCost;
            foreach (var column in VarianceColumns.All)
            {
                column.Set(total, column.Get(total) + column.Get(line));
            }
        }

        return total;
    }

    private static decimal Round(decimal value) => LedgerContract.Amount(value);

    private static VarianceLine Fixed(string key, decimal standard, decimal actual) =>
        new() { Key = key, Kind = key, StandardCost = Round(standard), ActualCost = Round(actual) };

    private static VarianceLine Material(MaterialVarianceInput input)
    {
        var scrap = (input.ActualScrapQuantity - input.PlannedScrapQuantity) * input.StandardPrice;
        var usage = (input.ActualQuantity - input.StandardQuantity) * input.StandardPrice;
        var line = new VarianceLine
        {
            Key = input.Key,
            Kind = "material",
            ItemId = input.ItemId,
            StandardCost = Round(input.StandardQuantity * input.StandardPrice),
            ActualCost = Round(input.ActualCost),
            ScrapYieldVariance = Round(scrap),
            MaterialUsageVariance = Round(usage - scrap),
            MaterialPriceVariance = Round(input.ActualCost - (input.ActualQuantity * input.StandardPrice)),
        };

        // The parts are rounded one by one: the line keeps its own balance to the cent.
        line.MaterialUsageVariance += line.ActualCost - line.StandardCost - line.TotalVariance;
        return line;
    }

    private static VarianceLine Time(TimeVarianceInput input, string kind)
    {
        var standardHours = input.StandardMinutes / 60m;
        var actualHours = input.ActualMinutes / 60m;
        var line = new VarianceLine
        {
            Key = input.Key,
            Kind = kind,
            Label = input.Label,
            WorkCenterId = input.WorkCenterId,
            DepartmentCode = input.DepartmentCode,
            StandardCost = Round(standardHours * input.StandardRate),
            ActualCost = Round(input.ActualCost),
        };
        var efficiency = Round((actualHours - standardHours) * input.StandardRate);
        var rate = Round(input.ActualCost - (actualHours * input.StandardRate));
        rate += line.ActualCost - line.StandardCost - efficiency - rate;
        if (string.Equals(kind, "labor", StringComparison.Ordinal))
        {
            line.LaborEfficiencyVariance = efficiency;
            line.LaborRateVariance = rate;
        }
        else
        {
            line.MachineEfficiencyVariance = efficiency;
            line.MachineRateVariance = rate;
        }

        return line;
    }
}
