// <copyright file="FxSecurityTransactionTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The movements of the securities ledger (Laravel "SecurityTransactionType").</summary>
public static class FxSecurityTransactionTypes
{
    /// <summary>The value "buy".</summary>
    public const string Buy = "buy";

    /// <summary>The value "sell".</summary>
    public const string Sell = "sell";

    /// <summary>The value "coupon_receipt".</summary>
    public const string CouponReceipt = "coupon_receipt";

    /// <summary>The value "maturity_redemption".</summary>
    public const string MaturityRedemption = "maturity_redemption";

    /// <summary>The value "year_end_valuation".</summary>
    public const string YearEndValuation = "year_end_valuation";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Buy, Sell, CouponReceipt, MaturityRedemption, YearEndValuation];
}
