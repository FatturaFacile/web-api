// <copyright file="CloseProductionOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Closes a completed order at standard cost.</summary>
/// <param name="store">The order store.</param>
/// <param name="access">The approval roles.</param>
/// <param name="closer">The closing.</param>
/// <param name="reader">The order descriptions.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseProductionOrderCommandHandler(
    ProductionOrderStore store,
    ManufacturingApprovalAccess access,
    ProductionOrderCloser closer,
    ProductionOrderReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<CloseProductionOrderCommand, ProductionOrderDto>
{
    /// <inheritdoc/>
    public Task<ProductionOrderDto> Handle(CloseProductionOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductionOrderDto> HandleCoreAsync(CloseProductionOrderCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var order = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await closer.CloseAsync(order, request.PostingDate.Value ?? DateOnly.FromDateTime(clock.UtcNow), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
