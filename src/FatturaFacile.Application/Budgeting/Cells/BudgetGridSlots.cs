// <copyright file="BudgetGridSlots.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Budgeting.Common;
using FatturaFacile.Domain.Budgeting;

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>The columns of a grid: twelve months, or four quarters for a quarterly version.</summary>
public static class BudgetGridSlots
{
    private const int MonthsPerQuarter = 3;

    /// <summary>Gets the columns of a version.</summary>
    /// <param name="version">The version.</param>
    /// <returns>The columns.</returns>
    public static IReadOnlyList<BudgetGridSlotDto> Of(BudgetVersion version)
    {
        ArgumentNullException.ThrowIfNull(version);
        var quarterly = string.Equals(version.Granularity, BudgetGranularities.Quarterly, StringComparison.Ordinal);
        var size = quarterly ? MonthsPerQuarter : 1;
        var slots = new List<BudgetGridSlotDto>();
        for (var slot = 1; slot <= BudgetPeriods.Count / size; slot++)
        {
            var label = quarterly ? "Q" + slot.ToString(CultureInfo.InvariantCulture) : BudgetPeriods.Label(version, slot);
            slots.Add(new BudgetGridSlotDto(slot, label, ((slot - 1) * size) + 1, slot * size));
        }

        return slots;
    }

    /// <summary>Splits an amount in equal parts; the remainder of the division goes to the last part.</summary>
    /// <param name="amount">The amount, cut to the given decimals first.</param>
    /// <param name="parts">The number of parts.</param>
    /// <param name="decimals">The decimals.</param>
    /// <returns>The parts.</returns>
    public static IReadOnlyList<decimal> Split(decimal amount, int parts, int decimals)
    {
        var total = Math.Round(amount, decimals, MidpointRounding.ToZero);
        var share = Math.Round(total / parts, decimals, MidpointRounding.ToZero);
        decimal[] result = [.. Enumerable.Repeat(share, parts)];
        result[^1] = total - (share * (parts - 1));
        return result;
    }
}
