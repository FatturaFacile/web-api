// <copyright file="DecideSwapCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ShiftPlanning;
using MediatR;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>
/// Handles <see cref="DecideSwapCommand"/>. The manager approves only if both employees stay compliant after the exchange; a blocking
/// finding answers 422 and the request stays pending.
/// </summary>
/// <param name="swaps">The swap requests.</param>
/// <param name="assignments">The assignments.</param>
/// <param name="checker">The swap checker.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="actors">The actors.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DecideSwapCommandHandler(
    IRepository<RosterShiftSwapRequest> swaps,
    IRepository<RosterShiftAssignment> assignments,
    RosterSwapChecker checker,
    RosterPresenter presenter,
    RosterActors actors,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DecideSwapCommand, RosterSwapDto>
{
    /// <inheritdoc/>
    public Task<RosterSwapDto> Handle(DecideSwapCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void AssertCanTake(RosterTakeover takeover)
    {
        if (!string.Equals(takeover.Period.Status, RosterStatuses.Published, StringComparison.Ordinal))
        {
            throw RosterErrors.SwapNeedsPublished();
        }

        if (takeover.Report.HasBlocking)
        {
            throw new RosterComplianceException(takeover.Report.Issues);
        }
    }

    private async Task<RosterSwapDto> HandleCoreAsync(DecideSwapCommand request, CancellationToken cancellationToken)
    {
        var userId = actors.RequireUserId();
        var swap = await swaps.GetByIdAsync(request.SwapId, cancellationToken).ConfigureAwait(false) ?? throw RosterErrors.SwapNotFound();
        if (!string.Equals(swap.Status, RosterSwapStatuses.PendingManagerApproval, StringComparison.Ordinal))
        {
            throw RosterErrors.SwapNotAwaitingManager();
        }

        if (string.Equals(request.Decision, RespondToSwapCommandValidator.Approve, StringComparison.Ordinal))
        {
            await ExchangeAsync(swap, cancellationToken).ConfigureAwait(false);
            swap.Status = RosterSwapStatuses.Approved;
        }
        else
        {
            swap.Status = RosterSwapStatuses.Rejected;
            swap.RejectionReason = request.RejectionReason;
        }

        swap.ReviewedByUserId = userId;
        swap.ReviewedAt = clock.UtcNow;
        swaps.Update(swap);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.SwapAsync(swap, includeCost: true, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gives the offered shift to the colleague and, in a one-to-one swap, the colleague's shift to the requester.</summary>
    /// <param name="swap">The swap request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">A shift of the swap changed hands after the request.</exception>
    private async Task ExchangeAsync(RosterShiftSwapRequest swap, CancellationToken cancellationToken)
    {
        var shifts = await checker.LoadAsync(swap, cancellationToken).ConfigureAwait(false);
        var peerId = swap.TargetPeerEmployeeId!.Value;
        if (shifts.Offered.EmployeeId != swap.RequesterEmployeeId || (shifts.Counter is not null && shifts.Counter.EmployeeId != peerId))
        {
            throw RosterErrors.SwapChangedHands();
        }

        var takeovers = new List<RosterTakeover>();
        var toPeer = await checker.TakeOverAsync(shifts, shifts.Offered, peerId, cancellationToken).ConfigureAwait(false);
        AssertCanTake(toPeer);
        takeovers.Add(toPeer);
        if (shifts.Counter is not null)
        {
            var toRequester = await checker.TakeOverAsync(shifts, shifts.Counter, swap.RequesterEmployeeId, cancellationToken).ConfigureAwait(false);
            AssertCanTake(toRequester);
            takeovers.Add(toRequester);
        }

        foreach (var takeover in takeovers)
        {
            takeover.Shift.EmployeeId = takeover.TakerId;
            takeover.Shift.EstimatedLaborCost = takeover.Report.EstimatedLaborCost;
            takeover.Shift.SurchargeBreakdownJson = RosterJson.WriteSurcharges(takeover.Report.Surcharges);
            takeover.Shift.ComplianceWarningsJson = RosterJson.WriteIssues(takeover.Report.Issues);
            assignments.Update(takeover.Shift);
        }
    }
}
