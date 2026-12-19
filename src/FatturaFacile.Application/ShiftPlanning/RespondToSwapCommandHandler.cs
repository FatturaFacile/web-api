// <copyright file="RespondToSwapCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Handles <see cref="RespondToSwapCommand"/>.</summary>
/// <param name="swaps">The swap requests.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="periods">The roster periods.</param>
/// <param name="templates">The templates.</param>
/// <param name="actors">The actors.</param>
/// <param name="validator">The compliance validator.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RespondToSwapCommandHandler(
    IRepository<RosterShiftSwapRequest> swaps,
    IRepository<RosterShiftAssignment> assignments,
    IRepository<RosterSchedulePeriod> periods,
    IRepository<RosterShiftTemplate> templates,
    RosterActors actors,
    RosterComplianceValidator validator,
    RosterPresenter presenter,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RespondToSwapCommand, RosterSwapDto>
{
    /// <inheritdoc/>
    public Task<RosterSwapDto> Handle(RespondToSwapCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RosterSwapDto> HandleCoreAsync(RespondToSwapCommand request, CancellationToken cancellationToken)
    {
        var peerId = await actors.RequireEmployeeIdAsync(cancellationToken).ConfigureAwait(false);
        var swap = await swaps.GetByIdAsync(request.SwapId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.SwapNotFound();
        if (!string.Equals(swap.Status, RosterSwapStatuses.PendingPeerAcceptance, StringComparison.Ordinal))
        {
            throw RosterErrors.SwapNotPending();
        }

        if (peerId == swap.RequesterEmployeeId || (swap.TargetPeerEmployeeId is not null && swap.TargetPeerEmployeeId != peerId))
        {
            throw RosterErrors.SwapNotOffered();
        }

        if (string.Equals(request.Decision, RespondToSwapCommandValidator.Approve, StringComparison.Ordinal))
        {
            await AssertCanTakeAsync(swap, peerId, cancellationToken).ConfigureAwait(false);
            swap.TargetPeerEmployeeId = peerId;
            swap.Status = RosterSwapStatuses.PendingManagerApproval;
            swap.PeerRespondedAt = clock.UtcNow;
        }
        else if (swap.TargetPeerEmployeeId is not null)
        {
            // A colleague declining a broadcast leaves the offer open for the others.
            swap.Status = RosterSwapStatuses.Rejected;
            swap.PeerRespondedAt = clock.UtcNow;
            swap.RejectionReason = "peer_declined";
        }

        swaps.Update(swap);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.SwapAsync(swap, includeCost: false, cancellationToken).ConfigureAwait(false);
    }

    private async Task AssertCanTakeAsync(RosterShiftSwapRequest swap, Guid peerId, CancellationToken cancellationToken)
    {
        var offered = await assignments.GetByIdAsync(swap.ShiftAssignmentId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.SwapShiftGone();
        var counterId = swap.TargetShiftAssignmentId;
        if (counterId is { } id && await assignments.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is null)
        {
            throw RosterErrors.SwapShiftGone();
        }

        var period = await periods.GetByIdAsync(offered.RosterSchedulePeriodId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.PeriodNotFound();
        if (!string.Equals(period.Status, RosterStatuses.Published, StringComparison.Ordinal))
        {
            throw RosterErrors.SwapNeedsPublished();
        }

        var template = await templates.GetByIdAsync(offered.ShiftTemplateId, cancellationToken).ConfigureAwait(false);
        var planned = new RosterPlannedShift(offered.Id, peerId, offered.StartAt, offered.EndAt, template?.BreakMinutes ?? 0, template?.IsOnCall ?? false, template?.NightSurchargeApplicable ?? true);
        Guid[] excluded = counterId is { } counter ? [offered.Id, counter] : [offered.Id];
        var report = await validator.ValidateAsync(period.Jurisdiction, planned, offered.RequiredRoleOrSkillId, excluded, cancellationToken).ConfigureAwait(false);
        if (report.HasBlocking)
        {
            throw new RosterComplianceException(report.Issues);
        }
    }
}
