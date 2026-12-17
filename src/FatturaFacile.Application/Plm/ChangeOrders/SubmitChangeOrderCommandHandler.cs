// <copyright file="SubmitChangeOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Sends a draft with approvers and links for approval.</summary>
/// <param name="store">The store.</param>
/// <param name="reader">The reader.</param>
/// <param name="orders">The orders.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class SubmitChangeOrderCommandHandler(ChangeOrderStore store, ChangeOrderReader reader, IRepository<ChangeOrder> orders, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitChangeOrderCommand, ChangeOrderDto>
{
    /// <inheritdoc/>
    public Task<ChangeOrderDto> Handle(SubmitChangeOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChangeOrderDto> HandleCoreAsync(SubmitChangeOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(order.Status, ChangeOrderVocabulary.Draft, StringComparison.Ordinal))
        {
            throw PlmErrors.OrderNotDraft();
        }

        var rows = await store.ListApprovalsAsync(order.Id, cancellationToken).ConfigureAwait(false);
        if (!rows.Any(a => a.Department is null))
        {
            throw PlmErrors.OrderApproversRequired();
        }

        await store.EnsureAffectsSomethingAsync(order.Id, cancellationToken).ConfigureAwait(false);
        order.Status = ChangeOrderVocabulary.InReview;
        order.WorkflowStage = ChangeOrderVocabulary.StageSubmitted;
        order.SubmittedAt = clock.UtcNow;
        orders.Update(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
