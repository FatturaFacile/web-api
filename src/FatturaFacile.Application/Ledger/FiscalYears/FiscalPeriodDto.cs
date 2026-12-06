// <copyright file="FiscalPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.FiscalYears;

/// <summary>
/// A fiscal period as the API returns it (Laravel "FiscalPeriodResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="FiscalYearId">The fiscal year.</param>
/// <param name="PeriodNumber">The number of the period.</param>
/// <param name="PeriodName">The name.</param>
/// <param name="StartDate">The first day, "yyyy-MM-dd".</param>
/// <param name="EndDate">The last day, "yyyy-MM-dd".</param>
/// <param name="Status">The status.</param>
/// <param name="IsFiduciaryLocked">Whether the fiduciary locked the period.</param>
/// <param name="FiduciaryLockedAt">The instant of the fiduciary lock.</param>
/// <param name="FiduciaryLockedBy">Who locked the period for the fiduciary.</param>
/// <param name="FiduciaryLockReason">The reason of the fiduciary lock.</param>
public sealed record FiscalPeriodDto(
    Guid Id,
    Guid? TenantId,
    Guid FiscalYearId,
    int PeriodNumber,
    string PeriodName,
    string StartDate,
    string EndDate,
    string Status,
    bool IsFiduciaryLocked,
    string? FiduciaryLockedAt,
    string? FiduciaryLockedBy,
    string? FiduciaryLockReason)
{
    /// <summary>
    /// Builds the DTO of a period.
    /// </summary>
    /// <param name="period">The period.</param>
    /// <returns>The DTO.</returns>
    public static FiscalPeriodDto From(FiscalPeriod period)
    {
        ArgumentNullException.ThrowIfNull(period);
        return new FiscalPeriodDto(
            period.Id,
            period.TenantId,
            period.FiscalYearId,
            period.PeriodNumber,
            period.PeriodName,
            LedgerDateFormat.Day(period.StartDate),
            LedgerDateFormat.Day(period.EndDate),
            period.Status,
            period.IsFiduciaryLocked,
            LedgerDateFormat.Instant(period.FiduciaryLockedAt),
            period.FiduciaryLockedBy,
            period.FiduciaryLockReason);
    }
}
