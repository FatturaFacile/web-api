// <copyright file="CloseRetailReservationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="CloseRetailReservationCommand"/>.</summary>
/// <param name="reservations">The holds.</param>
/// <param name="feed">The channel feed.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseRetailReservationCommandHandler(
    IRepository<RetailStockReservation> reservations,
    RetailChannelFeed feed,
    IUnitOfWork unitOfWork) : IRequestHandler<CloseRetailReservationCommand, RetailReservationClosedDto>
{
    /// <inheritdoc/>
    public Task<RetailReservationClosedDto> Handle(CloseRetailReservationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetailReservationClosedDto> HandleCoreAsync(CloseRetailReservationCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        // A hold that ran out can no longer be committed.
        await feed.ExpireHoldsAsync(cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var found = await reservations.ListAsync(
            r => r.Reference == request.Reference && r.Status == RetailStockReservationStatuses.Active,
            cancellationToken).ConfigureAwait(false);
        foreach (var row in found)
        {
            var reservation = (await reservations.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false))!;
            reservation.Status = request.Status;
            await feed.StageAsync(
                RetailChannelEventTypes.StockUpdated,
                reservation.Channel,
                RetailChannelFeed.StockPayload(reservation.ProductId, reservation.WarehouseId),
                cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        return new RetailReservationClosedDto(request.Reference, found.Count);
    }
}
