// <copyright file="StartWorkOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Handles <see cref="StartWorkOrderCommand"/>.</summary>
/// <param name="orders">The work orders.</param>
/// <param name="assets">The assets.</param>
/// <param name="stopper">The status keeper of the assets.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class StartWorkOrderCommandHandler(
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<ManagedAsset> assets,
    MaintenanceAssetStopper stopper,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<StartWorkOrderCommand, MaintenanceWorkOrderDto>
{
    /// <inheritdoc/>
    public Task<MaintenanceWorkOrderDto> Handle(StartWorkOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MaintenanceWorkOrderDto> HandleCoreAsync(StartWorkOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.WorkOrderNotFound();
        if (!string.Equals(order.Status, MaintenanceStatuses.Scheduled, StringComparison.Ordinal))
        {
            throw AssetManagementErrors.WorkOrderNotStartable(order.WorkOrderNumber, order.Status);
        }

        var stops = request.StopsAsset.Value ?? true;
        order.Status = MaintenanceStatuses.InProgress;
        order.StartedAt = clock.UtcNow;
        order.DowntimeStartedAt = stops ? clock.UtcNow : null;
        orders.Update(order);
        if (stops)
        {
            var asset = await assets.GetByIdAsync(order.AssetId, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.AssetNotFound();
            stopper.Stop(asset);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<MaintenanceWorkOrderDto>(order);
    }
}
