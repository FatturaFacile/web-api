// <copyright file="ReleaseStockReservationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// Handles <see cref="ReleaseStockReservationCommand"/> (the legacy "StockReservationController::release").
/// </summary>
/// <param name="reservations">The reservations.</param>
/// <param name="releaser">The reservation releaser.</param>
public sealed class ReleaseStockReservationCommandHandler(IRepository<StockReservation> reservations, StockReservationReleaser releaser)
    : IRequestHandler<ReleaseStockReservationCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(ReleaseStockReservationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(ReleaseStockReservationCommand command, CancellationToken cancellationToken)
    {
        var reservation = await reservations.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockReservation), command.Id);
        return await releaser.ReleaseAsync(reservation, cancellationToken).ConfigureAwait(false);
    }
}
