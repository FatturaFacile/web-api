// <copyright file="SignOffDepartmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Application.Plm.Documents;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Records a departmental sign-off; four approvals approve the order.</summary>
/// <param name="store">The store.</param>
/// <param name="reader">The reader.</param>
/// <param name="orders">The orders.</param>
/// <param name="approvals">The approvals.</param>
/// <param name="access">The access.</param>
/// <param name="currentUser">The currentUser.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class SignOffDepartmentCommandHandler(ChangeOrderStore store, ChangeOrderReader reader, IRepository<ChangeOrder> orders, IRepository<ChangeApproval> approvals, PlmApprovalAccess access, ICurrentUserService currentUser, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<SignOffDepartmentCommand, ChangeOrderDto>
{
    /// <inheritdoc/>
    public Task<ChangeOrderDto> Handle(SignOffDepartmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChangeOrderDto> HandleCoreAsync(SignOffDepartmentCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var order = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (order.Status is not (ChangeOrderVocabulary.Draft or ChangeOrderVocabulary.InReview or ChangeOrderVocabulary.Approved))
        {
            throw PlmErrors.OrderNotInReview();
        }

        if (string.Equals(order.Status, ChangeOrderVocabulary.Draft, StringComparison.Ordinal))
        {
            await store.EnsureAffectsSomethingAsync(order.Id, cancellationToken).ConfigureAwait(false);
        }

        var department = request.Department.Value!;
        var userId = currentUser.UserId ?? Guid.Empty;
        var approve = string.Equals(request.Decision.Value, "approve", StringComparison.Ordinal);
        var now = clock.UtcNow;
        var rows = await store.ListApprovalsAsync(order.Id, cancellationToken).ConfigureAwait(false);
        var existing = rows.FirstOrDefault(a => string.Equals(a.Department, department, StringComparison.Ordinal));
        var row = existing ?? new ChangeApproval { ChangeOrderId = order.Id, Department = department };
        row.ApproverId = userId;
        row.Sequence = PlmVocabulary.ApprovalDepartments.TakeWhile(d => !string.Equals(d, department, StringComparison.Ordinal)).Count() + 1;
        row.Status = approve ? ChangeOrderVocabulary.StepApproved : ChangeOrderVocabulary.StepRejected;
        row.ActorRole = request.ActorRole.Value;
        row.Comment = request.Comment.Value;
        row.DecidedAt = now;
        row.SignOffHash = SignOffHash.Compute(order, department, userId, request.Decision.Value!, now);
        if (existing is null)
        {
            await approvals.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            approvals.Update(row);
        }

        order.SubmittedAt ??= now;
        if (!approve)
        {
            order.Status = ChangeOrderVocabulary.Rejected;
            order.WorkflowStage = ChangeOrderVocabulary.StageRejected;
            order.DecidedAt = now;
            order.RejectionReason = request.Comment.Value;
        }
        else if (!string.Equals(order.Status, ChangeOrderVocabulary.Approved, StringComparison.Ordinal))
        {
            var complete = DepartmentSignoffs.Complete([.. rows.Where(a => a != existing), row])
                && !rows.Any(a => a.Department is null && string.Equals(a.Status, ChangeOrderVocabulary.StepPending, StringComparison.Ordinal));
            order.Status = complete ? ChangeOrderVocabulary.Approved : ChangeOrderVocabulary.InReview;
            order.WorkflowStage = complete ? ChangeOrderVocabulary.StageApproved : ChangeOrderVocabulary.StageEvaluation;
            order.DecidedAt = complete ? now : null;
        }

        orders.Update(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
