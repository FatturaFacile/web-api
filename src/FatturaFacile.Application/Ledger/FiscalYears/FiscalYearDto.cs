// <copyright file="FiscalYearDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// A fiscal year as the API returns it (Laravel "FiscalYearResource"). The periods are only present when they were loaded.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="YearCode">The year code.</param>
/// <param name="StartDate">The first day, "yyyy-MM-dd".</param>
/// <param name="EndDate">The last day, "yyyy-MM-dd".</param>
/// <param name="Status">The status.</param>
/// <param name="IsLocked">Whether the year is locked.</param>
/// <param name="ClosedAt">The instant of the closing, ISO 8601.</param>
/// <param name="ReopenedAt">The instant of the last reopening, ISO 8601.</param>
/// <param name="ReopenedBy">The user who last reopened the year.</param>
/// <param name="ReopenReason">The reason of the last reopening.</param>
/// <param name="AgmApprovedAt">The instant of the AGM approval, ISO 8601.</param>
/// <param name="AgmApprovedBy">The user who recorded the approval.</param>
/// <param name="AgmResolutionReference">The reference of the AGM resolution.</param>
/// <param name="Periods">The periods of the year by number, or <see langword="null"/> when not loaded.</param>
public sealed record FiscalYearDto(
    Guid Id,
    Guid? TenantId,
    string YearCode,
    string StartDate,
    string EndDate,
    string Status,
    bool IsLocked,
    string? ClosedAt,
    string? ReopenedAt,
    Guid? ReopenedBy,
    string? ReopenReason,
    string? AgmApprovedAt,
    Guid? AgmApprovedBy,
    string? AgmResolutionReference,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<FiscalPeriodDto>? Periods)
{
    /// <summary>
    /// Builds the DTO of a year.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="periods">The periods of the year, or <see langword="null"/> to leave them out.</param>
    /// <returns>The DTO.</returns>
    public static FiscalYearDto From(FiscalYear year, IEnumerable<FiscalPeriod>? periods = null)
    {
        ArgumentNullException.ThrowIfNull(year);
        return new FiscalYearDto(
            year.Id,
            year.TenantId,
            year.YearCode,
            LedgerDateFormat.Day(year.StartDate),
            LedgerDateFormat.Day(year.EndDate),
            year.Status,
            year.IsLocked,
            LedgerDateFormat.Instant(year.ClosedAt),
            LedgerDateFormat.Instant(year.ReopenedAt),
            year.ReopenedBy,
            year.ReopenReason,
            LedgerDateFormat.Instant(year.AgmApprovedAt),
            year.AgmApprovedBy,
            year.AgmResolutionReference,
            periods is null ? null : [.. periods.OrderBy(p => p.PeriodNumber).Select(FiscalPeriodDto.From)]);
    }
}
