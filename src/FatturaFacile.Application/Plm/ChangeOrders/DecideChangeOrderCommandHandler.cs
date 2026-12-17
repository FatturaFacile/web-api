// <copyright file="DecideChangeOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Records the decision of the next approver; the last approval approves the order.</summary>
/// <param name="store">The store.</param>
/// <param name="reader">The reader.</param>
/// <param name="orders">The orders.</param>
/// <param name="approvals">The approvals.</param>
/// <param name="currentUser">The currentUser.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class DecideChangeOrderCommandHandler(ChangeOrderStore store, ChangeOrderReader reader, IRepository<ChangeOrder> orders, IRepository<ChangeApproval> approvals, ICurrentUserService currentUser, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<DecideChangeOrderCommand, ChangeOrderDto>
{
    /// <inheritdoc/>
    public Task<ChangeOrderDto> Handle(DecideChangeOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChangeOrderDto> HandleCoreAsync(DecideChangeOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(order.Status, ChangeOrderVocabulary.InReview, StringComparison.Ordinal))
        {
            throw PlmErrors.OrderNotInReview();
        }

        var rows = await store.ListApprovalsAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var pending = rows.Where(a => a.Department is null && string.Equals(a.Status, ChangeOrderVocabulary.StepPending, StringComparison.Ordinal)).ToList();
        if (pending.Count == 0 || pending[0].ApproverId != currentUser.UserId)
        {
            throw PlmErrors.NotYourTurn();
        }

        var step = pending[0];
        var approve = string.Equals(request.Decision.Value, "approve", StringComparison.Ordinal);
        var now = clock.UtcNow;
        step.Status = approve ? ChangeOrderVocabulary.StepApproved : ChangeOrderVocabulary.StepRejected;
        step.DecidedAt = now;
        step.Comment = request.Comment.Value;
        step.SignOffHash = SignOffHash.Compute(order, step.Id.ToString(), step.ApproverId, request.Decision.Value!, now);
        approvals.Update(step);
        if (!approve)
        {
            order.Status = ChangeOrderVocabulary.Rejected;
            order.WorkflowStage = ChangeOrderVocabulary.StageRejected;
            order.DecidedAt = now;
            order.RejectionReason = request.Comment.Value;
        }
        else if (pending.Count == 1)
        {
            order.Status = ChangeOrderVocabulary.Approved;
            order.WorkflowStage = ChangeOrderVocabulary.StageApproved;
            order.DecidedAt = now;
        }

        orders.Update(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
