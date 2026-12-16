// <copyright file="OverviewBucketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>The KPIs of a group of positions: a currency or an asset class.</summary>
public sealed record OverviewBucketDto
{
    /// <summary>Gets the number of positions.</summary>
    public int Positions { get; init; }

    /// <summary>Gets the market value (clean price).</summary>
    public decimal MarketValue { get; init; }

    /// <summary>Gets the accrued coupon (rateo).</summary>
    public decimal AccruedRateo { get; init; }

    /// <summary>Gets the cost.</summary>
    public decimal Cost { get; init; }

    /// <summary>Gets the unrealised result.</summary>
    public decimal UnrealizedPnl { get; init; }

    /// <summary>Gets the realised result.</summary>
    public decimal RealizedPnl { get; init; }

    /// <summary>Gets the annual income at the coupons.</summary>
    public decimal AnnualIncome { get; init; }

    /// <summary>Gets the income received.</summary>
    public decimal IncomeReceived { get; init; }

    /// <summary>Gets the yield in percent: the annual income over the market value, or <see langword="null"/> without market value.</summary>
    public decimal? YieldPercent { get; init; }
}
