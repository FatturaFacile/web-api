// <copyright file="RosterSwapChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Loads the shifts of a swap and checks them in the hands of the employees who would take them.</summary>
/// <param name="assignments">The assignments.</param>
/// <param name="periods">The roster periods.</param>
/// <param name="templates">The templates.</param>
/// <param name="validator">The compliance validator.</param>
public sealed class RosterSwapChecker(
    IRepository<RosterShiftAssignment> assignments,
    IRepository<RosterSchedulePeriod> periods,
    IRepository<RosterShiftTemplate> templates,
    RosterComplianceValidator validator)
{
    /// <summary>Loads the shifts of a swap.</summary>
    /// <param name="swap">The swap request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shifts, or null when one of them no longer exists.</returns>
    public Task<RosterSwapShifts?> TryLoadAsync(RosterShiftSwapRequest swap, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(swap);
        return TryLoadCoreAsync(swap, cancellationToken);
    }

    /// <summary>Loads the shifts of a swap.</summary>
    /// <param name="swap">The swap request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shifts.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">A shift of the swap no longer exists.</exception>
    public async Task<RosterSwapShifts> LoadAsync(RosterShiftSwapRequest swap, CancellationToken cancellationToken) =>
        await TryLoadAsync(swap, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.SwapShiftGone();

    /// <summary>Checks the shift an employee would take over, with both swapped shifts left out of the plan the employee is checked against.</summary>
    /// <param name="shifts">The shifts of the swap.</param>
    /// <param name="incoming">The shift the employee would take.</param>
    /// <param name="takerId">The employee who would take it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The shift, its roster and the outcome of the rules.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The roster of the shift does not exist.</exception>
    public Task<RosterTakeover> TakeOverAsync(RosterSwapShifts shifts, RosterShiftAssignment incoming, Guid takerId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(shifts);
        ArgumentNullException.ThrowIfNull(incoming);
        return TakeOverCoreAsync(shifts, incoming, takerId, cancellationToken);
    }

    /// <summary>Shows what a swap waiting for the manager changes for both employees: each shift as it is and as it would be in the new hands.</summary>
    /// <param name="swap">The swap request, with a colleague who accepted it.</param>
    /// <param name="shifts">The shifts of the swap.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The impact.</returns>
    public Task<RosterSwapImpactDto> ImpactAsync(RosterShiftSwapRequest swap, RosterSwapShifts shifts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(swap);
        ArgumentNullException.ThrowIfNull(shifts);
        return ImpactCoreAsync(swap, shifts, cancellationToken);
    }

    private static RosterSwapSideDto SideOf(RosterTakeover takeover) => new()
    {
        AssignmentId = takeover.Shift.Id,
        CurrentEmployeeId = takeover.Shift.EmployeeId,
        NewEmployeeId = takeover.TakerId,
        Current = new RosterSwapSnapshotDto { ComplianceWarnings = RosterJson.ReadIssues(takeover.Shift.ComplianceWarningsJson), EstimatedLaborCost = takeover.Shift.EstimatedLaborCost },
        After = new RosterSwapSnapshotDto { ComplianceWarnings = takeover.Report.Issues, EstimatedLaborCost = takeover.Report.EstimatedLaborCost },
        HasBlocking = takeover.Report.HasBlocking,
    };

    private async Task<RosterSwapShifts?> TryLoadCoreAsync(RosterShiftSwapRequest swap, CancellationToken cancellationToken)
    {
        var offered = await assignments.GetByIdAsync(swap.ShiftAssignmentId, cancellationToken).ConfigureAwait(false);
        if (offered is null)
        {
            return null;
        }

        if (swap.TargetShiftAssignmentId is not { } counterId)
        {
            return new RosterSwapShifts(offered, Counter: null);
        }

        var counter = await assignments.GetByIdAsync(counterId, cancellationToken).ConfigureAwait(false);
        return counter is null ? null : new RosterSwapShifts(offered, counter);
    }

    private async Task<RosterTakeover> TakeOverCoreAsync(RosterSwapShifts shifts, RosterShiftAssignment incoming, Guid takerId, CancellationToken cancellationToken)
    {
        var period = await periods.GetByIdAsync(incoming.RosterSchedulePeriodId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.PeriodNotFound();
        var template = await templates.GetByIdAsync(incoming.ShiftTemplateId, cancellationToken).ConfigureAwait(false);
        var planned = RosterPlannedShifts.Of(incoming, takerId, template);
        var report = await validator.ValidateAsync(period.Jurisdiction, planned, incoming.RequiredRoleOrSkillId, shifts.Ids, cancellationToken).ConfigureAwait(false);
        return new RosterTakeover(incoming, period, takerId, report);
    }

    private async Task<RosterSwapImpactDto> ImpactCoreAsync(RosterShiftSwapRequest swap, RosterSwapShifts shifts, CancellationToken cancellationToken)
    {
        var peer = SideOf(await TakeOverAsync(shifts, shifts.Offered, swap.TargetPeerEmployeeId!.Value, cancellationToken).ConfigureAwait(false));
        var requester = shifts.Counter is null
            ? null
            : SideOf(await TakeOverAsync(shifts, shifts.Counter, swap.RequesterEmployeeId, cancellationToken).ConfigureAwait(false));
        return new RosterSwapImpactDto
        {
            PeerTakesOfferedShift = peer,
            RequesterTakesCounterShift = requester,
            CanApprove = !peer.HasBlocking && requester is not { HasBlocking: true },
        };
    }
}
