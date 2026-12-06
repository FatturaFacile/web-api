// <copyright file="PayableBatchListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Payables;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The columns of the payment batches grid.
/// </summary>
public static class PayableBatchListing
{
    /// <summary>
    /// Gets the column map.
    /// </summary>
    public static GridColumnMap<PayablePaymentRun> Columns { get; } = new GridColumnMap<PayablePaymentRun>()
        .Add("id", r => r.Id)
        .Add("number", r => r.RunNumber)
        .Add("cutoff_date", r => r.CutoffDate)
        .Add("currency", r => r.Currency)
        .Add("executed_at", r => r.ExecutedAt)
        .Add("created_at", r => r.CreatedAt);
}
