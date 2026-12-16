// <copyright file="ExchangeRateSyncRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.Currencies.Sync;

/// <summary>A run of a rate provider (Laravel "SyncRunResource").</summary>
/// <param name="Id">The run.</param>
/// <param name="Provider">The provider.</param>
/// <param name="Status">The status.</param>
/// <param name="Trigger">What started it.</param>
/// <param name="StartedAt">When it started.</param>
/// <param name="FinishedAt">When it ended.</param>
/// <param name="RatesCount">The rates stored.</param>
/// <param name="DerivedCount">The derived rates stored.</param>
/// <param name="LatestRateDate">The day of the latest rate stored.</param>
/// <param name="ErrorMessage">The error of a failed run.</param>
/// <param name="CreatedAt">When the run was requested.</param>
public sealed record ExchangeRateSyncRunDto(
    Guid Id,
    string Provider,
    string Status,
    string Trigger,
    DateTime? StartedAt,
    DateTime? FinishedAt,
    int RatesCount,
    int DerivedCount,
    DateOnly? LatestRateDate,
    string? ErrorMessage,
    DateTime? CreatedAt)
{
    /// <summary>Presents a stored run.</summary>
    /// <param name="run">The run.</param>
    /// <returns>The resource.</returns>
    public static ExchangeRateSyncRunDto From(ExchangeRateSyncRun run)
    {
        ArgumentNullException.ThrowIfNull(run);
        return new ExchangeRateSyncRunDto(
            run.Id, run.Provider, run.Status, run.Trigger, run.StartedAt, run.FinishedAt, run.RatesCount, run.DerivedCount, run.LatestRateDate, run.ErrorMessage, run.CreatedAt);
    }
}
