// <copyright file="TimeAndMaterialsCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Costing;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Arithmetic of a time and materials draft (Mod 081): the markup (ricarico) on recharged costs, never on hours, and the billing
/// cap, which bounds everything billed under the contract: a line that would cross it is cut to what is left and the lines
/// after it are dropped.
/// </summary>
public static class TimeAndMaterialsCalculator
{
    /// <summary>Gets the amount recharged for a cost with the markup added.</summary>
    /// <param name="cost">The cost.</param>
    /// <param name="markupPercent">The markup percentage.</param>
    /// <returns>The recharged amount.</returns>
    public static decimal WithMarkup(decimal cost, decimal markupPercent) => CostFigures.Amount(cost * (1m + (markupPercent / 100m)));

    /// <summary>Applies the cap to the amounts of the lines, in order.</summary>
    /// <param name="amounts">The amount of every line.</param>
    /// <param name="capAmount">The cap, or <see langword="null"/> for none.</param>
    /// <param name="alreadyBilled">What was billed before.</param>
    /// <returns>The billed amounts and what the cap cut.</returns>
    public static CapResult ApplyCap(IReadOnlyList<decimal> amounts, decimal? capAmount, decimal alreadyBilled)
    {
        ArgumentNullException.ThrowIfNull(amounts);
        if (capAmount is not { } cap)
        {
            return new CapResult([.. amounts.Select(CostFigures.Amount)], 0m);
        }

        var room = Math.Max(cap - alreadyBilled, 0m);
        var billed = new List<decimal>(amounts.Count);
        var lost = 0m;
        foreach (var amount in amounts)
        {
            var take = Math.Min(amount, room);
            billed.Add(CostFigures.Amount(take));
            room -= take;
            lost += amount - take;
        }

        return new CapResult(billed, CostFigures.Amount(lost));
    }
}
