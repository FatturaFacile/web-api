// <copyright file="ListProductionTransactionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Handles <see cref="ListProductionTransactionsQuery"/>.</summary>
/// <param name="store">The orders.</param>
/// <param name="movements">The material movements.</param>
/// <param name="confirmations">The confirmations.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListProductionTransactionsQueryHandler(
    ProductionOrderStore store,
    IRepository<ProductionMaterialMovement> movements,
    IRepository<ProductionOperationConfirmation> confirmations,
    IMapper mapper) : IRequestHandler<ListProductionTransactionsQuery, ProductionTransactionsDto>
{
    /// <inheritdoc/>
    public Task<ProductionTransactionsDto> Handle(ListProductionTransactionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductionTransactionsDto> HandleCoreAsync(ListProductionTransactionsQuery request, CancellationToken cancellationToken)
    {
        var id = (await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false)).Id;
        var moved = await movements.ListAsync(m => m.ProductionOrderId == id, cancellationToken).ConfigureAwait(false);
        var confirmed = await confirmations.ListAsync(c => c.ProductionOrderId == id, cancellationToken).ConfigureAwait(false);
        return new ProductionTransactionsDto(
            [.. moved.OrderBy(m => m.CreatedAt).ThenBy(m => m.Id).Select(mapper.Map<MaterialMovementDto>)],
            [.. confirmed.OrderBy(c => c.ConfirmedAt).ThenBy(c => c.Id).Select(mapper.Map<OperationConfirmationDto>)]);
    }
}
