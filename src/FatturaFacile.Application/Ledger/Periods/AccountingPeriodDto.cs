// <copyright file="AccountingPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// An accounting period.
/// </summary>
public sealed record AccountingPeriodDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? CompanyId { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public Guid FiscalYearId { get; init; }

    /// <summary>Gets the ledger.</summary>
    public string LedgerType { get; init; } = string.Empty;

    /// <summary>Gets the number of the period.</summary>
    public int PeriodNumber { get; init; }

    /// <summary>Gets the name.</summary>
    public string PeriodName { get; init; } = string.Empty;

    /// <summary>Gets the first day.</summary>
    public DateOnly StartDate { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly EndDate { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether it is the adjustment period.</summary>
    public bool IsSpecial { get; init; }

    /// <summary>Gets a value indicating whether the fiduciary locked it.</summary>
    public bool IsFiduciaryLocked { get; init; }

    /// <summary>Gets the version of the status and locks.</summary>
    public long RowVersion { get; init; }
}
