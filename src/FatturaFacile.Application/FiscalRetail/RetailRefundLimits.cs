// <copyright file="RetailRefundLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>How much of a sale may still be given back by each method, given how it was paid and what was returned already.</summary>
public static class RetailRefundLimits
{
    /// <summary>The difference the cash rounding can make.</summary>
    public const decimal Rounding = 0.05m;

    /// <summary>Tells whether an amount may be given back by a method.</summary>
    /// <param name="method">The refund method.</param>
    /// <param name="amount">The amount, without the part that goes back to gift cards.</param>
    /// <param name="paid">How the sale was paid.</param>
    /// <param name="earlier">The earlier returns of the sale.</param>
    /// <returns><see langword="true"/> when the payments of the sale cover it.</returns>
    public static bool Covers(string method, decimal amount, RetailSalePaid paid, IReadOnlyCollection<RetailReturn> earlier)
    {
        ArgumentNullException.ThrowIfNull(paid);
        ArgumentNullException.ThrowIfNull(earlier);
        var left = Left(method, paid, earlier);
        return amount <= 0m || (left > 0m && amount <= left + Rounding);
    }

    private static decimal Left(string method, RetailSalePaid paid, IReadOnlyCollection<RetailReturn> earlier)
    {
        var cash = earlier.Where(r => Is(r.RefundMethod, RetailRefundMethods.Cash)).Sum(r => r.CashRefunded);
        var card = earlier.Where(r => Is(r.RefundMethod, RetailRefundMethods.Card)).Sum(r => r.OtherRefunded);
        var credit = earlier.Where(r => Is(r.RefundMethod, RetailRefundMethods.StoreCredit)).Sum(r => r.OtherRefunded);
        var other = earlier.Where(r => Is(r.RefundMethod, RetailRefundMethods.Other)).Sum(r => r.OtherRefunded);

        // "other" settles the open account first; only the excess has used up money already received.
        var money = paid.Cash + paid.Electronic + paid.Loyalty - cash - card - credit - Math.Max(0m, other - paid.Account);
        return method switch
        {
            RetailRefundMethods.Cash => Math.Min(paid.Cash - cash, money),
            RetailRefundMethods.Card => Math.Min(paid.Electronic - card, money),
            RetailRefundMethods.StoreCredit => money,
            _ => paid.Cash + paid.Electronic + paid.Loyalty + paid.Account - cash - card - credit - other,
        };
    }

    private static bool Is(string actual, string expected) => string.Equals(actual, expected, StringComparison.Ordinal);
}
