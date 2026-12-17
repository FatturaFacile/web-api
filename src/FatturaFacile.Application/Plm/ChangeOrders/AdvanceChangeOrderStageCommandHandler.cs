// <copyright file="AdvanceChangeOrderStageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Moves an order along the workflow without skipping its checks.</summary>
/// <param name="store">The store.</param>
/// <param name="reader">The reader.</param>
/// <param name="orders">The orders.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class AdvanceChangeOrderStageCommandHandler(ChangeOrderStore store, ChangeOrderReader reader, IRepository<ChangeOrder> orders, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<AdvanceChangeOrderStageCommand, ChangeOrderDto>
{
    /// <inheritdoc/>
    public Task<ChangeOrderDto> Handle(AdvanceChangeOrderStageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChangeOrderDto> HandleCoreAsync(AdvanceChangeOrderStageCommand request, CancellationToken cancellationToken)
    {
        var order = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var target = request.WorkflowStage.Value!;
        if (!ChangeOrderVocabulary.CanAdvance(order.WorkflowStage, target))
        {
            throw PlmErrors.InvalidStageTransition();
        }

        if (string.Equals(order.WorkflowStage, target, StringComparison.Ordinal))
        {
            return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
        }

        if (string.Equals(target, ChangeOrderVocabulary.StageReleased, StringComparison.Ordinal))
        {
            throw PlmErrors.StageRequiresImplementation();
        }

        if (string.Equals(target, ChangeOrderVocabulary.StageSubmitted, StringComparison.Ordinal))
        {
            await store.EnsureAffectsSomethingAsync(order.Id, cancellationToken).ConfigureAwait(false);
            order.SubmittedAt ??= clock.UtcNow;
        }

        if (string.Equals(target, ChangeOrderVocabulary.StageApproved, StringComparison.Ordinal))
        {
            var rows = await store.ListApprovalsAsync(order.Id, cancellationToken).ConfigureAwait(false);
            if (!DepartmentSignoffs.Complete(rows) || rows.Any(a => a.Department is null && string.Equals(a.Status, ChangeOrderVocabulary.StepPending, StringComparison.Ordinal)))
            {
                throw PlmErrors.DepartmentApprovalsRequired();
            }
        }

        if (string.Equals(target, ChangeOrderVocabulary.StageApproved, StringComparison.Ordinal) || string.Equals(target, ChangeOrderVocabulary.StageRejected, StringComparison.Ordinal))
        {
            order.DecidedAt = clock.UtcNow;
        }

        order.WorkflowStage = target;
        order.Status = ChangeOrderVocabulary.StatusOf(target);
        orders.Update(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
