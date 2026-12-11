// <copyright file="GeneratePickListCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// Handles <see cref="GeneratePickListCommand"/>.
/// </summary>
/// <param name="warehouses">The warehouses.</param>
/// <param name="builder">The pick list builder.</param>
/// <param name="dtos">The DTO builder.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GeneratePickListCommandHandler(IRepository<Warehouse> warehouses, PickListBuilder builder, StockPickListDtoBuilder dtos, IUnitOfWork unitOfWork)
    : IRequestHandler<GeneratePickListCommand, StockPickListDto>
{
    /// <inheritdoc/>
    public Task<StockPickListDto> Handle(GeneratePickListCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockPickListDto> HandleCoreAsync(GeneratePickListCommand command, CancellationToken cancellationToken)
    {
        var warehouseId = command.WarehouseId.Value!.Value;
        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), warehouseId);
        var requests = command.Items.Value!
            .Select(r => (r.StockItemId.Value!.Value, r.Quantity.Value!.Value, r.LotId.Value))
            .ToList();
        var list = await builder.BuildAsync(warehouse, requests, command.AssignedPickerUserId.Value, (command.OriginDocumentType.Value, command.OriginDocumentId.Value), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await dtos.BuildAsync([list], cancellationToken).ConfigureAwait(false))[0];
    }
}
