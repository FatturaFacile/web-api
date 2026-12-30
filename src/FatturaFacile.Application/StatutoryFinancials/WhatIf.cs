// <copyright file="WhatIf.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The simulation parameters of the indicators; only the given ones change the figures.</summary>
public sealed record WhatIf
{
    /// <summary>Gets the change of the EBITDA in percent.</summary>
    public decimal? EbitdaChangePercent { get; init; }

    /// <summary>Gets the change of the revenue in percent.</summary>
    public decimal? RevenueChangePercent { get; init; }

    /// <summary>Gets the change of the debt service in percent.</summary>
    public decimal? DebtServiceChangePercent { get; init; }

    /// <summary>Gets the added opening liquidity.</summary>
    public decimal? ExtraLiquidity { get; init; }

    /// <summary>Gets the expected cash flow of the horizon.</summary>
    public decimal? ExpectedCashFlowSixMonths { get; init; }

    /// <summary>Gets the debt service of the horizon.</summary>
    public decimal? DebtServiceSixMonths { get; init; }

    /// <summary>Gets the opening liquidity.</summary>
    public decimal? OpeningLiquidity { get; init; }

    /// <summary>Gets the given parameters by their request name.</summary>
    /// <returns>The values as decimal strings.</returns>
    public IReadOnlyDictionary<string, string> Given() =>
        new (string Name, decimal? Value)[]
        {
            ("ebitda_change_percent", EbitdaChangePercent),
            ("revenue_change_percent", RevenueChangePercent),
            ("debt_service_change_percent", DebtServiceChangePercent),
            ("extra_liquidity", ExtraLiquidity),
            ("expected_cash_flow_6m", ExpectedCashFlowSixMonths),
            ("debt_service_6m", DebtServiceSixMonths),
            ("opening_liquidity", OpeningLiquidity),
        }
        .Where(p => p.Value is not null)
        .ToDictionary(p => p.Name, p => SfMoney.Text(p.Value!.Value), StringComparer.Ordinal);
}
