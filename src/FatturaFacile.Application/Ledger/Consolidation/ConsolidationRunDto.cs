// <copyright file="ConsolidationRunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// A consolidation run as the API returns it (Laravel "ConsolidationRunResource"). The snapshots and totals are kept as the JSON they
/// were saved as.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="GroupId">The group.</param>
/// <param name="FiscalPeriodId">The fiscal period.</param>
/// <param name="Version">The version of the run of the group and period.</param>
/// <param name="Status">The status: completed or locked.</param>
/// <param name="GroupCurrency">The currency of the figures.</param>
/// <param name="YearStart">The first day of the fiscal year, as yyyy-MM-dd.</param>
/// <param name="PeriodStart">The first day of the period, as yyyy-MM-dd.</param>
/// <param name="PeriodEnd">The last day of the period, as yyyy-MM-dd.</param>
/// <param name="InputFingerprint">The fingerprint of the inputs.</param>
/// <param name="Members">The members as they were consolidated.</param>
/// <param name="Rates">The exchange rates that were used.</param>
/// <param name="Warnings">The warnings of the run.</param>
/// <param name="Totals">The totals of the consolidated statements.</param>
/// <param name="LockedAt">The moment the run was locked, as ISO 8601.</param>
/// <param name="LockedBy">The user that locked the run.</param>
/// <param name="CreatedBy">The user that made the run.</param>
/// <param name="CreatedAt">The moment the run was made, as ISO 8601.</param>
/// <param name="Adjustments">The adjustments with their lines, or <see langword="null"/> when they are not loaded.</param>
public sealed record ConsolidationRunDto(
    Guid Id,
    Guid GroupId,
    Guid FiscalPeriodId,
    int Version,
    string Status,
    string GroupCurrency,
    string YearStart,
    string PeriodStart,
    string PeriodEnd,
    string InputFingerprint,
    JsonElement Members,
    JsonElement Rates,
    JsonElement Warnings,
    JsonElement Totals,
    string? LockedAt,
    Guid? LockedBy,
    Guid? CreatedBy,
    string? CreatedAt,
    IReadOnlyList<ConsolidationAdjustmentDto>? Adjustments)
{
    /// <summary>
    /// Builds the DTO of a run.
    /// </summary>
    /// <param name="run">The run.</param>
    /// <param name="adjustments">The adjustments with their lines, or <see langword="null"/> to leave them out.</param>
    /// <returns>The DTO.</returns>
    public static ConsolidationRunDto From(ConsolidationRun run, IReadOnlyList<ConsolidationAdjustmentDto>? adjustments)
    {
        ArgumentNullException.ThrowIfNull(run);
        return new ConsolidationRunDto(
            run.Id,
            run.GroupId,
            run.FiscalPeriodId,
            run.Version,
            run.Status,
            run.GroupCurrency,
            LedgerDateFormat.Day(run.YearStart),
            LedgerDateFormat.Day(run.PeriodStart),
            LedgerDateFormat.Day(run.PeriodEnd),
            run.InputFingerprint,
            Parse(run.MembersSnapshotJson),
            Parse(run.RatesJson),
            Parse(run.WarningsJson),
            Parse(run.TotalsJson),
            LedgerDateFormat.Instant(run.LockedAt),
            run.LockedBy,
            run.CreatedBy,
            LedgerDateFormat.Instant(run.CreatedAt),
            adjustments);
    }

    private static JsonElement Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
