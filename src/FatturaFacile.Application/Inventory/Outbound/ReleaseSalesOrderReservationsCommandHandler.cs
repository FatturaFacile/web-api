// <copyright file="ReleaseSalesOrderReservationsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Inventory.Outbound;

/// <summary>
/// Handles <see cref="ReleaseSalesOrderReservationsCommand"/> (the legacy "OutboundController::releaseReservations").
/// </summary>
/// <param name="orders">The sales orders.</param>
/// <param name="releaser">The sales order releaser.</param>
public sealed class ReleaseSalesOrderReservationsCommandHandler(IRepository<SalesOrder> orders, SalesOrderStockReleaser releaser)
    : IRequestHandler<ReleaseSalesOrderReservationsCommand, ReleasedReservationsDto>
{
    /// <inheritdoc/>
    public Task<ReleasedReservationsDto> Handle(ReleaseSalesOrderReservationsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReleasedReservationsDto> HandleCoreAsync(ReleaseSalesOrderReservationsCommand command, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(SalesOrder), command.Id);
        return new ReleasedReservationsDto(await releaser.ReleaseAsync(order, cancellationToken).ConfigureAwait(false));
    }
}
