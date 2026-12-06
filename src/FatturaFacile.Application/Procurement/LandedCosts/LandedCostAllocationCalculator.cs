// <copyright file="LandedCostAllocationCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.LandedCosts;

/// <summary>
/// Splits a landed cost on receipt lines (Laravel "LandedCostService::allocate"): by the value of the accepted goods at cost,
/// by their weight or by their quantity; the rounding remainder goes to the line with the largest basis.
/// </summary>
public static class LandedCostAllocationCalculator
{
    /// <summary>
    /// The basis of a receipt line for an allocation method.
    /// </summary>
    /// <param name="method">The allocation method (see <see cref="LandedCostTypes"/>).</param>
    /// <param name="quantityAccepted">The accepted quantity of the line.</param>
    /// <param name="unitCost">The unit cost of the receipt line, when valued.</param>
    /// <param name="unitPrice">The unit price of the order line, used when the receipt line has no unit cost.</param>
    /// <param name="unitWeight">The unit weight of the order line, when known.</param>
    /// <returns>The basis (four decimals).</returns>
    public static decimal BasisOf(string method, decimal quantityAccepted, decimal? unitCost, decimal unitPrice, decimal? unitWeight) => method switch
    {
        LandedCostTypes.ByValue => ProcurementDecimal.Round(quantityAccepted * (unitCost ?? unitPrice), 4),
        LandedCostTypes.ByWeight => ProcurementDecimal.Round(quantityAccepted * (unitWeight ?? 0m), 4),
        _ => ProcurementDecimal.Round(quantityAccepted, 4),
    };

    /// <summary>
    /// Splits an amount on the lines that have a positive basis.
    /// </summary>
    /// <param name="amount">The amount to allocate (two decimals).</param>
    /// <param name="bases">The bases of the receipt lines; the lines without a positive basis get no share.</param>
    /// <returns>The shares, in the order of the lines (empty when no line has a basis).</returns>
    public static IReadOnlyList<LandedCostShare> Allocate(decimal amount, IReadOnlyList<LandedCostBasis> bases)
    {
        ArgumentNullException.ThrowIfNull(bases);
        var positive = bases.Where(b => b.Basis > 0m).ToList();
        if (positive.Count == 0)
        {
            return [];
        }

        var total = positive.Sum(b => b.Basis);
        var shares = positive.ConvertAll(b => ProcurementDecimal.Round(amount * b.Basis / total));
        var largest = 0;
        for (var index = 1; index < positive.Count; index++)
        {
            if (positive[index].Basis > positive[largest].Basis)
            {
                largest = index;
            }
        }

        shares[largest] += amount - shares.Sum();
        return [.. positive.Select((b, index) => new LandedCostShare(b.PurchaseReceiptId, b.PurchaseReceiptLineId, b.Basis, shares[index]))];
    }
}
