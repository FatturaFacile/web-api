// <copyright file="GetRetailTicketQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="GetRetailTicketQuery"/>.</summary>
/// <param name="orders">The orders.</param>
/// <param name="presenter">The presenter.</param>
public sealed class GetRetailTicketQueryHandler(IRepository<PosOrder> orders, RetailTicketPresenter presenter) : IRequestHandler<GetRetailTicketQuery, RetailTicketDto>
{
    /// <inheritdoc/>
    public Task<RetailTicketDto> Handle(GetRetailTicketQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetailTicketDto> HandleCoreAsync(GetRetailTicketQuery request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return order is not null && PosOrderStatuses.IsSettled(order.Status)
            ? await presenter.PresentAsync(order, cancellationToken).ConfigureAwait(false)
            : throw EntityNotFoundException.For(nameof(PosOrder), request.Id);
    }
}
