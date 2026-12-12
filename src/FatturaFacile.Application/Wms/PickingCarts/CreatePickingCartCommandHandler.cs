// <copyright file="CreatePickingCartCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// Handles <see cref="CreatePickingCartCommand"/>.
/// </summary>
/// <param name="carts">The carts.</param>
/// <param name="synchronizer">The compartment synchronizer.</param>
/// <param name="reader">The presenter.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreatePickingCartCommandHandler(IRepository<PickingCart> carts, PickingCartSlotSynchronizer synchronizer, PickingCartReader reader, ITenantProvider tenants, IUnitOfWork unitOfWork)
    : IRequestHandler<CreatePickingCartCommand, PickingCartDto>
{
    /// <inheritdoc />
    public Task<PickingCartDto> Handle(CreatePickingCartCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingCartDto> HandleCoreAsync(CreatePickingCartCommand command, CancellationToken cancellationToken)
    {
        var cart = new PickingCart(
            command.WarehouseId.Value!.Value,
            command.Code.Value!,
            command.Barcode.Value,
            command.SlotCount.Value!.Value,
            command.Status.Value ?? WmsCartStatuses.Available,
            command.Notes.Value);
        cart.AssignTenant(tenants.TenantId);
        await carts.AddAsync(cart, cancellationToken).ConfigureAwait(false);
        await synchronizer.SyncAsync(cart, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([cart], cancellationToken).ConfigureAwait(false))[0];
    }
}
