// <copyright file="DeletePickingCartCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// Handles <see cref="DeletePickingCartCommand"/>.
/// </summary>
/// <param name="carts">The carts.</param>
/// <param name="synchronizer">The compartment synchronizer.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeletePickingCartCommandHandler(IRepository<PickingCart> carts, PickingCartSlotSynchronizer synchronizer, IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePickingCartCommand, Unit>
{
    /// <inheritdoc />
    public Task<Unit> Handle(DeletePickingCartCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeletePickingCartCommand command, CancellationToken cancellationToken)
    {
        var cart = await carts.GetByIdAsync(command.PickingCartId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.PickingCartNotFound();
        if (string.Equals(cart.Status, WmsCartStatuses.InUse, StringComparison.Ordinal))
        {
            throw WmsErrors.CartInUse();
        }

        await synchronizer.RemoveAllAsync(cart, cancellationToken).ConfigureAwait(false);
        carts.Remove(cart);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
