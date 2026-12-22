// <copyright file="UpdateGelatoOrderStatusCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ArtisanalGelato;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Orders;

/// <summary>
/// Handles <see cref="UpdateGelatoOrderStatusCommand"/>.
/// </summary>
/// <param name="orders">The orders repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The AutoMapper instance.</param>
public sealed class UpdateGelatoOrderStatusCommandHandler(
    IRepository<GelatoOrder> orders,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<UpdateGelatoOrderStatusCommand, GelatoOrderDto>
{
    /// <inheritdoc/>
    public Task<GelatoOrderDto> Handle(UpdateGelatoOrderStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GelatoOrderDto> HandleCoreAsync(UpdateGelatoOrderStatusCommand request, CancellationToken cancellationToken)
    {

        var order = await orders.GetByIdAsync(request.OrderId, cancellationToken).ConfigureAwait(false)
            ?? throw ArtisanalGelatoErrors.OrderNotFound();

        var targetStatus = request.Status.Value!;
        if (!GelatoOrderStatuses.CanTransition(order.Status, targetStatus))
        {
            throw ArtisanalGelatoErrors.InvalidOrderTransition(order.Status, targetStatus);
        }

        order.Status = targetStatus;
        orders.Update(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<GelatoOrderDto>(order);
    }
}
