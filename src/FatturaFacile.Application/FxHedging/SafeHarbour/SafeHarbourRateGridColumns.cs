// <copyright file="SafeHarbourRateGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.SafeHarbour;

/// <summary>The columns of the list of safe harbour rates a client may sort and filter by.</summary>
public static class SafeHarbourRateGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<FxSafeHarbourRate> Map { get; } = new GridColumnMap<FxSafeHarbourRate>()
        .Add("id", r => r.Id)
        .Add("fiscal_year", r => r.FiscalYear)
        .Add("currency", r => r.Currency)
        .Add("direction", r => r.Direction)
        .Add("category", r => r.Category)
        .Add("min_lending_rate", r => r.MinLendingRate)
        .Add("max_borrowing_rate", r => r.MaxBorrowingRate);
}
