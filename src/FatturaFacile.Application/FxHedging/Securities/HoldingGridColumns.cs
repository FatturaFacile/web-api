// <copyright file="HoldingGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>The columns of the list of positions.</summary>
public static class HoldingGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<FxSecuritiesHolding> Map { get; } = new GridColumnMap<FxSecuritiesHolding>()
        .Add("id", h => h.Id)
        .Add("isin_code", h => h.IsinCode)
        .Add("security_name", h => h.SecurityName)
        .Add("currency", h => h.Currency)
        .Add("asset_class", h => h.AssetClass)
        .Add("quantity_nominal", h => h.QuantityNominal)
        .Add("current_market_price", h => h.CurrentMarketPrice)
        .Add("maturity_date", h => h.MaturityDate)
        .Add("status", h => h.Status)
        .Add("created_at", h => h.CreatedAt);
}
