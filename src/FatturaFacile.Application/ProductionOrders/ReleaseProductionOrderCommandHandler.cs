// <copyright file="ReleaseProductionOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Handles <see cref="ReleaseProductionOrderCommand"/>.</summary>
/// <param name="store">The orders.</param>
/// <param name="releaser">The release.</param>
/// <param name="reader">The reader.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReleaseProductionOrderCommandHandler(
    ProductionOrderStore store,
    ProductionReleaser releaser,
    ProductionOrderReader reader,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ReleaseProductionOrderCommand, ProductionOrderDto>
{
    /// <inheritdoc/>
    public Task<ProductionOrderDto> Handle(ReleaseProductionOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductionOrderDto> HandleCoreAsync(ReleaseProductionOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        store.Transition(order, ManufacturingProductionOrder.Released);
        await releaser.ReleaseAsync(order, cancellationToken).ConfigureAwait(false);
        order.ReleasedAt = clock.UtcNow;
        order.ReleasedBy = currentUser.UserId;
        store.Save(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
