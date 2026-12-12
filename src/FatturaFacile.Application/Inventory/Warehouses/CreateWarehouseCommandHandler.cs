// <copyright file="CreateWarehouseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Handles <see cref="CreateWarehouseCommand"/>.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class CreateWarehouseCommandHandler(IRepository<Warehouse> warehouses, WarehouseDetailBuilder builder)
    : IRequestHandler<CreateWarehouseCommand, WarehouseDetailDto>
{
    /// <inheritdoc/>
    public Task<WarehouseDetailDto> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WarehouseDetailDto> HandleCoreAsync(CreateWarehouseCommand command, CancellationToken cancellationToken)
    {
        var warehouse = new Warehouse(command.Code.Value!, command.Name.Value!);
        WarehouseApplier.Apply(warehouse, command);
        await warehouses.AddAsync(warehouse, cancellationToken).ConfigureAwait(false);
        return await builder.BuildOneAsync(warehouse, cancellationToken).ConfigureAwait(false);
    }
}
