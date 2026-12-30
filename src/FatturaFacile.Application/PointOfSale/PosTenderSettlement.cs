// <copyright file="PosTenderSettlement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>
/// Settles the payments of an order: a tender other than cash never exceeds what is due, only cash may be handed over in excess
/// (the change is taken off the cash) and in Switzerland the cash part is rounded to 0.05 CHF.
/// </summary>
public static class PosTenderSettlement
{
    /// <summary>Settles the payments.</summary>
    /// <param name="totalGross">The total of the order.</param>
    /// <param name="roundCash">Whether cash is rounded to five cents.</param>
    /// <param name="payments">The payments of the till.</param>
    /// <returns>The settlement.</returns>
    /// <exception cref="BusinessRuleViolationException">The payments are short or in excess.</exception>
    public static PosSettlement Settle(decimal totalGross, bool roundCash, IReadOnlyList<PosPaymentInput> payments)
    {
        ArgumentNullException.ThrowIfNull(payments);
        var tenders = new List<PosTender>();
        var nonCash = 0m;
        var tendered = 0m;
        foreach (var payment in payments)
        {
            var cash = string.Equals(payment.TenderType, PosTenderTypes.Cash, StringComparison.Ordinal);
            var amount = PosTotals.Money(cash ? payment.CashTendered ?? payment.Amount ?? 0m : payment.Amount ?? 0m);
            if (amount <= 0m)
            {
                continue;
            }

            tendered += cash ? amount : 0m;
            nonCash += cash ? 0m : amount;
            tenders.Add(new PosTender(payment.TenderType!, amount, cash ? amount : null, cash ? 0m : null, payment));
        }

        if (nonCash > totalGross)
        {
            throw Excess(totalGross, nonCash);
        }

        var due = totalGross - nonCash;
        var cashDue = roundCash && due > 0m ? Math.Round(due * 20m, 0, MidpointRounding.AwayFromZero) / 20m : due;
        if (cashDue == 0m && tendered > 0m)
        {
            throw Excess(totalGross, nonCash + tendered);
        }

        if (tendered < cashDue || (tenders.Count == 0 && totalGross > 0m))
        {
            throw new BusinessRuleViolationException(
                "pos_payment_short",
                "The amount paid does not cover the total.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["due"] = cashDue, ["paid"] = tendered });
        }

        GiveChange(tenders, tendered - cashDue);
        return new PosSettlement(cashDue - due, tendered - cashDue, [.. tenders.Where(t => t.Amount > 0m)]);
    }

    private static BusinessRuleViolationException Excess(decimal total, decimal paid) =>
        new(
            "pos_payment_excess",
            "The payments exceed the total.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["total"] = total, ["paid"] = paid });

    private static void GiveChange(List<PosTender> tenders, decimal change)
    {
        // The change comes off the last cash lines first.
        for (var index = tenders.Count - 1; index >= 0 && change > 0m; index--)
        {
            var tender = tenders[index];
            if (tender.CashTendered is null)
            {
                continue;
            }

            var taken = Math.Min(change, tender.Amount);
            tenders[index] = tender with { Amount = tender.Amount - taken, ChangeGiven = taken };
            change -= taken;
        }
    }
}
