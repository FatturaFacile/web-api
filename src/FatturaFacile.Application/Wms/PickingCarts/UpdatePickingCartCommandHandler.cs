// <copyright file="UpdatePickingCartCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// Handles <see cref="UpdatePickingCartCommand"/>.
/// </summary>
/// <param name="carts">The carts.</param>
/// <param name="synchronizer">The compartment synchronizer.</param>
/// <param name="reader">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdatePickingCartCommandHandler(IRepository<PickingCart> carts, PickingCartSlotSynchronizer synchronizer, PickingCartReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePickingCartCommand, PickingCartDto>
{
    /// <inheritdoc />
    public Task<PickingCartDto> Handle(UpdatePickingCartCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingCartDto> HandleCoreAsync(UpdatePickingCartCommand command, CancellationToken cancellationToken)
    {
        var cart = await carts.GetByIdAsync(command.PickingCartId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.PickingCartNotFound();
        var relabels = (command.SlotCount.Value is { } count && count != cart.SlotCount) || command.Code.Value is not null || command.Barcode.HasValue;
        var inUse = string.Equals(cart.Status, WmsCartStatuses.InUse, StringComparison.Ordinal);
        if (inUse && (relabels || string.Equals(command.Status.Value, WmsCartStatuses.Maintenance, StringComparison.Ordinal)))
        {
            throw WmsErrors.CartInUse();
        }

        if (!inUse && string.Equals(command.Status.Value, WmsCartStatuses.InUse, StringComparison.Ordinal))
        {
            throw WmsErrors.CartStatusManaged();
        }

        cart.Change(
            command.Code.Value ?? cart.Code,
            command.Barcode.HasValue ? command.Barcode.Value : cart.Barcode,
            command.SlotCount.Value ?? cart.SlotCount,
            command.Status.Value ?? cart.Status,
            command.Notes.HasValue ? command.Notes.Value : cart.Notes);
        carts.Update(cart);
        if (relabels)
        {
            await synchronizer.SyncAsync(cart, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([cart], cancellationToken).ConfigureAwait(false))[0];
    }
}
