// <copyright file="GetPosOrderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Handles <see cref="GetPosOrderQuery"/>.</summary>
/// <param name="orders">The orders.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetPosOrderQueryHandler(IRepository<PosOrder> orders, PosOrderPresenter presenter) : IRequestHandler<GetPosOrderQuery, PosOrderDto>
{
    /// <inheritdoc/>
    public Task<PosOrderDto> Handle(GetPosOrderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PosOrderDto> HandleCoreAsync(GetPosOrderQuery request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosOrder), request.Id);
        return await presenter.PresentAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
