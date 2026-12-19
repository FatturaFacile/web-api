// <copyright file="LmAccrualLedger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.LeaveManagement;

/// <summary>
/// The balance of an employee for a fiscal year and leave type: carry-over, accrual, curtailment, leave taken and planned.
/// The Laravel table "lm_employee_leave_accrual_ledgers".
/// </summary>
public sealed class LmAccrualLedger : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the employee.</summary>
    public Guid EmployeeId { get; set; }

    /// <summary>Gets or sets the policy the ledger accrues by.</summary>
    public Guid? PolicyId { get; set; }

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the country.</summary>
    public string Country { get; set; } = LmCountries.Switzerland;

    /// <summary>Gets or sets the leave type code.</summary>
    public string LeaveType { get; set; } = string.Empty;

    /// <summary>Gets or sets the unit of the balances.</summary>
    public string UnitMode { get; set; } = LmUnitModes.Days;

    /// <summary>Gets or sets the balance carried over from the previous year.</summary>
    public decimal PriorYearCarryOver { get; set; }

    /// <summary>Gets or sets the amount accrued in the year.</summary>
    public decimal AccruedYtd { get; set; }

    /// <summary>Gets or sets the reduction of art. 329b CO.</summary>
    public decimal CurtailmentReductionYtd { get; set; }

    /// <summary>Gets or sets the leave taken in the year.</summary>
    public decimal TakenYtd { get; set; }

    /// <summary>Gets or sets the approved leave still to come.</summary>
    public decimal PlannedApprovedFuture { get; set; }

    /// <summary>Gets or sets the leave waiting for approval.</summary>
    public decimal PendingApprovalAmount { get; set; }

    /// <summary>Gets or sets the balance expected at the end of the year.</summary>
    public decimal ProjectedYearEndBalance { get; set; }

    /// <summary>Gets or sets the entitlement of the year for the employee.</summary>
    public decimal AnnualEntitlementTarget { get; set; }

    /// <summary>Gets or sets the day the carried over balance expires.</summary>
    public DateOnly? ExpirationDeadlineDate { get; set; }

    /// <summary>Gets or sets the carried over balance that is still to be taken.</summary>
    public decimal ExpiringCarryOverAmount { get; set; }

    /// <summary>Gets or sets the alert level of the deadline, see <see cref="LmDeadlineAlertLevels"/>.</summary>
    public string DeadlineAlertLevel { get; set; } = LmDeadlineAlertLevels.None;

    /// <summary>Gets or sets the last month accrued (yyyy-MM).</summary>
    public string? LastAccruedPeriod { get; set; }

    /// <summary>Gets or sets the accrual journal as a JSON object by month.</summary>
    public string? AccrualJournalJson { get; set; }

    /// <summary>Gets or sets the free metadata as a JSON object.</summary>
    public string? MetadataJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
