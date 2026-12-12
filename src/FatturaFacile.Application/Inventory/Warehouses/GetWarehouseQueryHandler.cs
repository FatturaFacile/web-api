// <copyright file="GetWarehouseQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Handles <see cref="GetWarehouseQuery"/>.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class GetWarehouseQueryHandler(IRepository<Warehouse> warehouses, WarehouseDetailBuilder builder) : IRequestHandler<GetWarehouseQuery, WarehouseDetailDto>
{
    /// <inheritdoc/>
    public Task<WarehouseDetailDto> Handle(GetWarehouseQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WarehouseDetailDto> HandleCoreAsync(GetWarehouseQuery request, CancellationToken cancellationToken)
    {
        var warehouse = await warehouses.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), request.Id);
        return await builder.BuildOneAsync(warehouse, cancellationToken).ConfigureAwait(false);
    }
}
