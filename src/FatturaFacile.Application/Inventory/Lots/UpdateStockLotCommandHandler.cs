// <copyright file="UpdateStockLotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Changes a stock lot (the legacy "StockLotController@update"); the item of a lot never changes.
/// </summary>
/// <param name="lots">The stock lots.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class UpdateStockLotCommandHandler(IRepository<StockLot> lots, StockLotDtoBuilder builder)
    : IRequestHandler<UpdateStockLotCommand, StockLotDto>
{
    /// <inheritdoc/>
    public Task<StockLotDto> Handle(UpdateStockLotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockLotDto> HandleCoreAsync(UpdateStockLotCommand command, CancellationToken cancellationToken)
    {
        var lot = await lots.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockLot), command.Id);
        if (command.LotNumber.Value is { } number)
        {
            var id = lot.Id;
            var itemId = lot.StockItemId;
            if (await lots.AnyAsync(l => l.StockItemId == itemId && l.LotNumber == number && l.Id != id, cancellationToken).ConfigureAwait(false))
            {
                throw InventoryErrors.LotNumberTaken();
            }
        }

        StockLotApplier.ApplyChanges(lot, command);
        lots.Update(lot);
        return await builder.BuildOneAsync(lot, includeSerials: false, cancellationToken).ConfigureAwait(false);
    }
}
