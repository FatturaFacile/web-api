// <copyright file="LmViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Builds the views of the leave management records.</summary>
public static class LmViews
{
    /// <summary>Builds the view of a chain.</summary>
    /// <param name="source">The chain.</param>
    /// <param name="steps">The steps of the chain, in any order.</param>
    /// <returns>The view.</returns>
    public static LmChainDto Chain(LmApprovalChain source, IEnumerable<LmApprovalChainStep> steps)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(steps);
        return new LmChainDto
        {
            Id = source.Id,
            Name = source.Name,
            LeaveType = source.LeaveType,
            Country = source.Country,
            IsActive = source.IsActive,
            Steps =
            [
                .. steps.OrderBy(x => x.StepOrder).Select(x => new LmChainStepDto
                {
                    StepOrder = x.StepOrder,
                    Label = x.Label,
                    ApproverKind = x.ApproverKind,
                    ApproverRole = x.ApproverRole,
                    ApproverUserId = x.ApproverUserId,
                }),
            ],
        };
    }

    /// <summary>Builds the view of an accrual ledger.</summary>
    /// <param name="source">The ledger.</param>
    /// <param name="employee">The employee of the ledger, or null when unknown.</param>
    /// <returns>The view.</returns>
    public static LmLedgerDto Ledger(LmAccrualLedger source, Employee? employee)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new LmLedgerDto
        {
            Id = source.Id,
            EmployeeId = source.EmployeeId,
            EmployeeName = employee?.FullName,
            EmployeeNumber = employee?.EmployeeNumber,
            PolicyId = source.PolicyId,
            FiscalYear = source.FiscalYear,
            Country = source.Country,
            LeaveType = source.LeaveType,
            UnitMode = source.UnitMode,
            PriorYearCarryOver = source.PriorYearCarryOver,
            AccruedYtd = source.AccruedYtd,
            CurtailmentReductionYtd = source.CurtailmentReductionYtd,
            TakenYtd = source.TakenYtd,
            PlannedApprovedFuture = source.PlannedApprovedFuture,
            PendingApprovalAmount = source.PendingApprovalAmount,
            ProjectedYearEndBalance = source.ProjectedYearEndBalance,
            AnnualEntitlementTarget = source.AnnualEntitlementTarget,
            ExpirationDeadlineDate = source.ExpirationDeadlineDate is { } deadline ? LmDates.Text(deadline) : null,
            ExpiringCarryOverAmount = source.ExpiringCarryOverAmount,
            DeadlineAlertLevel = source.DeadlineAlertLevel,
            LastAccruedPeriod = source.LastAccruedPeriod,
            AccrualJournal = LmLedgerJson.Journal(source.AccrualJournalJson),
        };
    }

    /// <summary>Builds the view of a staffing threshold.</summary>
    /// <param name="source">The threshold.</param>
    /// <param name="department">The department of the threshold, or null when unknown.</param>
    /// <returns>The view.</returns>
    public static LmStaffingThresholdDto Threshold(LmStaffingThreshold source, Department? department)
    {
        ArgumentNullException.ThrowIfNull(source);
        return new LmStaffingThresholdDto
        {
            Id = source.Id,
            DepartmentId = source.DepartmentId,
            DepartmentName = department?.Name,
            MinPresentCount = source.MinPresentCount,
            MinPresentPercent = source.MinPresentPercent,
            EnforceHardBlock = source.EnforceHardBlock,
            EffectiveFrom = source.EffectiveFrom is { } from ? LmDates.Text(from) : null,
            EffectiveTo = source.EffectiveTo is { } to ? LmDates.Text(to) : null,
            Notes = source.Notes,
            IsActive = source.IsActive,
        };
    }

    /// <summary>Tells whether a delegation applies on a day.</summary>
    /// <param name="delegation">The delegation.</param>
    /// <param name="day">The day.</param>
    /// <returns>True when the delegation is not revoked and the day lies in its period.</returns>
    public static bool IsActiveAt(LmApprovalDelegation delegation, DateOnly day)
    {
        ArgumentNullException.ThrowIfNull(delegation);
        return delegation.RevokedAt is null && delegation.ValidFrom <= day && delegation.ValidTo >= day;
    }
}
