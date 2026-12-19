// <copyright file="RequestShiftSwapCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Handles <see cref="RequestShiftSwapCommand"/>.</summary>
/// <param name="assignments">The assignments.</param>
/// <param name="periods">The roster periods.</param>
/// <param name="swaps">The swap requests.</param>
/// <param name="employees">The employees.</param>
/// <param name="actors">The actors.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RequestShiftSwapCommandHandler(
    IRepository<RosterShiftAssignment> assignments,
    IRepository<RosterSchedulePeriod> periods,
    IRepository<RosterShiftSwapRequest> swaps,
    IRepository<HrEmployeeRecord> employees,
    RosterActors actors,
    RosterPresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RequestShiftSwapCommand, RosterSwapDto>
{
    /// <inheritdoc/>
    public Task<RosterSwapDto> Handle(RequestShiftSwapCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RosterSwapDto> HandleCoreAsync(RequestShiftSwapCommand request, CancellationToken cancellationToken)
    {
        var assignment = await assignments.GetByIdAsync(request.ShiftAssignmentId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw RosterErrors.UnknownReference("shift_assignment_id");
        var target = request.TargetShiftAssignmentId is { } targetId
            ? await assignments.GetByIdAsync(targetId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.UnknownReference("target_shift_assignment_id")
            : null;
        if (request.TargetPeerEmployeeId is { } peerId && await employees.GetByIdAsync(peerId, cancellationToken).ConfigureAwait(false) is null)
        {
            throw RosterErrors.UnknownReference("target_peer_employee_id");
        }

        var employeeId = await actors.RequireEmployeeIdAsync(cancellationToken).ConfigureAwait(false);
        if (assignment.EmployeeId != employeeId)
        {
            throw RosterErrors.NotYourShift();
        }

        var period = await periods.GetByIdAsync(assignment.RosterSchedulePeriodId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.PeriodNotFound();
        if (!string.Equals(period.Status, RosterStatuses.Published, StringComparison.Ordinal))
        {
            throw RosterErrors.SwapNeedsPublished();
        }

        var now = clock.UtcNow;
        if (assignment.StartAt <= now)
        {
            throw RosterErrors.ShiftStarted();
        }

        if (request.TargetPeerEmployeeId == employeeId)
        {
            throw RosterErrors.SwapWithSelf();
        }

        if (target is not null)
        {
            if (request.TargetPeerEmployeeId is null || target.EmployeeId != request.TargetPeerEmployeeId)
            {
                throw RosterErrors.CounterShiftNotPeers();
            }

            if (target.StartAt <= now)
            {
                throw RosterErrors.ShiftStarted();
            }
        }

        var offered = assignment.Id;
        var open = RosterSwapStatuses.Open;
        if (await swaps.AnyAsync(x => x.ShiftAssignmentId == offered && open.Contains(x.Status), cancellationToken).ConfigureAwait(false))
        {
            throw RosterErrors.SwapAlreadyOpen();
        }

        var swap = new RosterShiftSwapRequest
        {
            RequesterEmployeeId = employeeId,
            TargetPeerEmployeeId = request.TargetPeerEmployeeId,
            ShiftAssignmentId = assignment.Id,
            TargetShiftAssignmentId = target?.Id,
            Status = RosterSwapStatuses.PendingPeerAcceptance,
        };
        await swaps.AddAsync(swap, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.SwapAsync(swap, includeCost: false, cancellationToken).ConfigureAwait(false);
    }
}
