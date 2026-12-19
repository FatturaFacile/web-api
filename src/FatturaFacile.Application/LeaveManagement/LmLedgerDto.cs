// <copyright file="LmLedgerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>An accrual ledger as returned to clients.</summary>
public sealed record LmLedgerDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets the employee number.</summary>
    public string? EmployeeNumber { get; init; }

    /// <summary>Gets the policy.</summary>
    public Guid? PolicyId { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the leave type code.</summary>
    public string LeaveType { get; init; } = string.Empty;

    /// <summary>Gets the unit of the balances.</summary>
    public string UnitMode { get; init; } = string.Empty;

    /// <summary>Gets the balance carried over from the previous year.</summary>
    public decimal PriorYearCarryOver { get; init; }

    /// <summary>Gets the amount accrued in the year.</summary>
    public decimal AccruedYtd { get; init; }

    /// <summary>Gets the reduction of art. 329b CO.</summary>
    public decimal CurtailmentReductionYtd { get; init; }

    /// <summary>Gets the leave taken in the year.</summary>
    public decimal TakenYtd { get; init; }

    /// <summary>Gets the approved leave still to come.</summary>
    public decimal PlannedApprovedFuture { get; init; }

    /// <summary>Gets the leave waiting for approval.</summary>
    public decimal PendingApprovalAmount { get; init; }

    /// <summary>Gets the balance expected at the end of the year.</summary>
    public decimal ProjectedYearEndBalance { get; init; }

    /// <summary>Gets the entitlement of the year for the employee.</summary>
    public decimal AnnualEntitlementTarget { get; init; }

    /// <summary>Gets the day the carried over balance expires, yyyy-MM-dd.</summary>
    public string? ExpirationDeadlineDate { get; init; }

    /// <summary>Gets the carried over balance still to be taken.</summary>
    public decimal ExpiringCarryOverAmount { get; init; }

    /// <summary>Gets the alert level of the deadline.</summary>
    public string DeadlineAlertLevel { get; init; } = string.Empty;

    /// <summary>Gets the last month accrued (yyyy-MM).</summary>
    public string? LastAccruedPeriod { get; init; }

    /// <summary>Gets the accrual journal by month.</summary>
    public IReadOnlyDictionary<string, LmJournalEntryDto> AccrualJournal { get; init; } = new Dictionary<string, LmJournalEntryDto>(StringComparer.Ordinal);
}
