// <copyright file="ReleasePickWaveCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// Handles <see cref="ReleasePickWaveCommand"/> (the legacy "OutboundController::releaseWave").
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="releaser">The wave releaser.</param>
/// <param name="reader">The DTO builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="tenants">The active tenant.</param>
public sealed class ReleasePickWaveCommandHandler(IRepository<Warehouse> warehouses, IRepository<SalesOrder> orders, PickWaveReleaser releaser, PickWaveReader reader, IUnitOfWork unitOfWork, ITenantProvider tenants)
    : IRequestHandler<ReleasePickWaveCommand, PickWaveDto>
{
    /// <inheritdoc />
    public Task<PickWaveDto> Handle(ReleasePickWaveCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickWaveDto> HandleCoreAsync(ReleasePickWaveCommand command, CancellationToken cancellationToken)
    {
        var warehouseId = command.WarehouseId.Value!.Value;
        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), warehouseId);
        var ids = command.SalesOrderIds.Value!.Select(Guid.Parse).Distinct().ToArray();
        var found = await orders.ListAsync(o => ids.Contains(o.Id), cancellationToken).ConfigureAwait(false);
        var wave = await releaser.ReleaseAsync(warehouse, command.StagingBinId.Value!.Value, found, (command.AssignedPickerUserId.Value, tenants.TenantId), command.Notes.Value, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([wave], withLists: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
