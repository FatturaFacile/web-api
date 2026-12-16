// <copyright file="FxCouponFrequencies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The coupon frequencies of a security (Laravel "SecuritiesMath::FREQUENCIES").</summary>
public static class FxCouponFrequencies
{
    /// <summary>The value "none".</summary>
    public const string None = "none";

    /// <summary>The value "at_maturity".</summary>
    public const string AtMaturity = "at_maturity";

    /// <summary>The value "annual".</summary>
    public const string Annual = "annual";

    /// <summary>The value "semiannual".</summary>
    public const string Semiannual = "semiannual";

    /// <summary>The value "quarterly".</summary>
    public const string Quarterly = "quarterly";

    /// <summary>The value "monthly".</summary>
    public const string Monthly = "monthly";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [None, AtMaturity, Annual, Semiannual, Quarterly, Monthly];
}
