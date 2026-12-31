// <copyright file="CreateRetailTicketCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="CreateRetailTicketCommand"/>.</summary>
/// <param name="tickets">The ticket sales.</param>
/// <param name="orders">The orders.</param>
/// <param name="presenter">The presenter.</param>
public sealed class CreateRetailTicketCommandHandler(RetailTicketService tickets, IRepository<PosOrder> orders, RetailTicketPresenter presenter)
    : IRequestHandler<CreateRetailTicketCommand, RetailTicketResult>
{
    /// <inheritdoc/>
    public Task<RetailTicketResult> Handle(CreateRetailTicketCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetailTicketResult> HandleCoreAsync(CreateRetailTicketCommand request, CancellationToken cancellationToken)
    {
        var sold = await tickets.SellAsync(request, madeOffline: false, cancellationToken).ConfigureAwait(false);
        var order = (await orders.GetByIdAsync(sold.Order.Id, cancellationToken).ConfigureAwait(false))!;
        return new RetailTicketResult(await presenter.PresentAsync(order, cancellationToken).ConfigureAwait(false), sold.Created);
    }
}
