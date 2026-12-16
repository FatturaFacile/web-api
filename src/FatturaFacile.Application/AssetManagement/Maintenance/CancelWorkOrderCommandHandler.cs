// <copyright file="CancelWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Handles <see cref="CancelWorkOrderCommand"/>.</summary>
/// <param name="orders">The work orders.</param>
/// <param name="parts">The spare parts.</param>
/// <param name="assets">The assets.</param>
/// <param name="stopper">The status keeper of the assets.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CancelWorkOrderCommandHandler(
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<WorkOrderPart> parts,
    IRepository<ManagedAsset> assets,
    MaintenanceAssetStopper stopper,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CancelWorkOrderCommand, MaintenanceWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<MaintenanceWorkOrderDto> Handle(CancelWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MaintenanceWorkOrderDto> HandleCoreAsync(CancelWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.WorkOrderNotFound();
        if (MaintenanceStatuses.IsClosed(order.Status))
        {
            throw AssetManagementErrors.WorkOrderClosed(order.WorkOrderNumber, order.Status);
        }

        var orderId = order.Id;
        if (await parts.AnyAsync(p => p.WorkOrderId == orderId, cancellationToken).ConfigureAwait(false))
        {
            throw AssetManagementErrors.WorkOrderHasParts(order.WorkOrderNumber);
        }

        order.Status = MaintenanceStatuses.Cancelled;
        order.CancelledAt = clock.UtcNow;
        order.ResolutionNotes = request.Reason.Value;
        order.IsLocked = false;
        orders.Update(order);
        if (await assets.GetByIdAsync(order.AssetId, cancellationToken).ConfigureAwait(false) is { } asset)
        {
            await stopper.RestoreAsync(asset, order.Id, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MaintenanceWorkOrderDto>(order);
    }
}
