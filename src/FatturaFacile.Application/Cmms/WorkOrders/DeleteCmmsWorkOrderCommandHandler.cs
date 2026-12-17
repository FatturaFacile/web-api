// <copyright file="DeleteCmmsWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Handles <see cref="DeleteCmmsWorkOrderCommand"/>.</summary>
/// <param name="desk">The work order desk.</param>
/// <param name="orders">The work orders.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCmmsWorkOrderCommandHandler(CmmsWorkOrderDesk desk, IRepository<MaintenanceWorkOrder> orders, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCmmsWorkOrderCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCmmsWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCmmsWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(await desk.StatusAsync(order, cancellationToken).ConfigureAwait(false), CmmsWorkOrderVocabulary.Draft, StringComparison.Ordinal))
        {
            throw CmmsErrors.WorkOrderNotDraft();
        }

        orders.Remove(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
