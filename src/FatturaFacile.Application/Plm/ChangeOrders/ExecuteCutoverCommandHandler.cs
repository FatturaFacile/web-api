// <copyright file="ExecuteCutoverCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Plm.Common;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Executes the cutover of an order signed off by the four departments.</summary>
/// <param name="store">The store.</param>
/// <param name="reader">The reader.</param>
/// <param name="orders">The orders.</param>
/// <param name="cutover">The cutover.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class ExecuteCutoverCommandHandler(ChangeOrderStore store, ChangeOrderReader reader, IRepository<ChangeOrder> orders, RevisionCutover cutover, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<ExecuteCutoverCommand, ChangeOrderDto>
{
    /// <inheritdoc/>
    public Task<ChangeOrderDto> Handle(ExecuteCutoverCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChangeOrderDto> HandleCoreAsync(ExecuteCutoverCommand request, CancellationToken cancellationToken)
    {
        var order = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(order.Status, ChangeOrderVocabulary.Implemented, StringComparison.Ordinal))
        {
            throw PlmErrors.OrderAlreadyImplemented();
        }

        if (!string.Equals(order.Status, ChangeOrderVocabulary.Approved, StringComparison.Ordinal))
        {
            throw PlmErrors.OrderNotApproved();
        }

        if (!DepartmentSignoffs.Complete(await store.ListApprovalsAsync(order.Id, cancellationToken).ConfigureAwait(false)))
        {
            throw PlmErrors.DepartmentApprovalsRequired();
        }

        order.LotSerialCutoverCode = request.LotSerialCutoverCode.Value ?? order.LotSerialCutoverCode;
        var immediate = (request.ForceImmediateSafetyCutover.Value ?? false) || order.RequiresImmediateCutover;
        await cutover.ExecuteAsync(order, immediate, cancellationToken).ConfigureAwait(false);
        RevisionCutover.Release(order, clock.UtcNow);
        orders.Update(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
