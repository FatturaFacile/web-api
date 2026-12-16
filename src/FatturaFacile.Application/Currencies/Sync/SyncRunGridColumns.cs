// <copyright file="SyncRunGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.Currencies.Sync;

/// <summary>The grid columns of the synchronisation runs.</summary>
public static class SyncRunGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<ExchangeRateSyncRun> Map { get; } = new GridColumnMap<ExchangeRateSyncRun>()
        .Add("id", r => r.Id)
        .Add("provider", r => r.Provider)
        .Add("status", r => r.Status)
        .Add("trigger", r => r.Trigger)
        .Add("started_at", r => r.StartedAt)
        .Add("finished_at", r => r.FinishedAt)
        .Add("rates_count", r => r.RatesCount)
        .Add("derived_count", r => r.DerivedCount)
        .Add("latest_rate_date", r => r.LatestRateDate)
        .Add("created_at", r => r.CreatedAt);
}
