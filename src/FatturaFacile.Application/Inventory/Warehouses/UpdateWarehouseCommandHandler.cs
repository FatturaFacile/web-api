// <copyright file="UpdateWarehouseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Handles <see cref="UpdateWarehouseCommand"/>.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class UpdateWarehouseCommandHandler(IRepository<Warehouse> warehouses, WarehouseDetailBuilder builder)
    : IRequestHandler<UpdateWarehouseCommand, WarehouseDetailDto>
{
    /// <inheritdoc/>
    public Task<WarehouseDetailDto> Handle(UpdateWarehouseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WarehouseDetailDto> HandleCoreAsync(UpdateWarehouseCommand command, CancellationToken cancellationToken)
    {
        var warehouse = await warehouses.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), command.Id);
        WarehouseApplier.Apply(warehouse, command);
        warehouses.Update(warehouse);
        return await builder.BuildOneAsync(warehouse, cancellationToken).ConfigureAwait(false);
    }
}
