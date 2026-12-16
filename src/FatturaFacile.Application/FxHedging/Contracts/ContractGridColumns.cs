// <copyright file="ContractGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Contracts;

/// <summary>The columns of the list of contracts.</summary>
public static class ContractGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<FxDerivativeContract> Map { get; } = new GridColumnMap<FxDerivativeContract>()
        .Add("id", c => c.Id)
        .Add("contract_code", c => c.ContractCode)
        .Add("instrument_type", c => c.InstrumentType)
        .Add("hedge_purpose", c => c.HedgePurpose)
        .Add("buy_currency", c => c.BuyCurrency)
        .Add("sell_currency", c => c.SellCurrency)
        .Add("notional_amount", c => c.NotionalAmount)
        .Add("forward_strike_rate", c => c.ForwardStrikeRate)
        .Add("trade_date", c => c.TradeDate)
        .Add("value_date", c => c.ValueDate)
        .Add("maturity_date", c => c.MaturityDate)
        .Add("status", c => c.Status)
        .Add("created_at", c => c.CreatedAt);
}
