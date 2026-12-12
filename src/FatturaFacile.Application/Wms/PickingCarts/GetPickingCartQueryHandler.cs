// <copyright file="GetPickingCartQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.PickingCarts;

/// <summary>
/// Handles <see cref="GetPickingCartQuery"/>.
/// </summary>
/// <param name="carts">The carts.</param>
/// <param name="reader">The presenter.</param>
public sealed class GetPickingCartQueryHandler(IRepository<PickingCart> carts, PickingCartReader reader)
    : IRequestHandler<GetPickingCartQuery, PickingCartDto>
{
    /// <inheritdoc />
    public Task<PickingCartDto> Handle(GetPickingCartQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PickingCartDto> HandleCoreAsync(GetPickingCartQuery request, CancellationToken cancellationToken)
    {
        var cart = await carts.GetByIdAsync(request.PickingCartId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.PickingCartNotFound();
        return (await reader.PresentAsync([cart], cancellationToken).ConfigureAwait(false))[0];
    }
}
