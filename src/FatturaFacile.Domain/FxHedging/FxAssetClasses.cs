// <copyright file="FxAssetClasses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The asset classes of a securities position (Laravel "AssetClass").</summary>
public static class FxAssetClasses
{
    /// <summary>The value "time_deposit".</summary>
    public const string TimeDeposit = "time_deposit";

    /// <summary>The value "government_bond".</summary>
    public const string GovernmentBond = "government_bond";

    /// <summary>The value "corporate_bond".</summary>
    public const string CorporateBond = "corporate_bond";

    /// <summary>The value "money_market_fund".</summary>
    public const string MoneyMarketFund = "money_market_fund";

    /// <summary>The value "equity".</summary>
    public const string Equity = "equity";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [TimeDeposit, GovernmentBond, CorporateBond, MoneyMarketFund, Equity];
}
