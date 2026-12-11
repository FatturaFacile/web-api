// <copyright file="CreateStockLotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Creates a stock lot of an item (the legacy "StockLotController@store").
/// </summary>
/// <param name="lots">The stock lots.</param>
/// <param name="items">The stock items.</param>
/// <param name="builder">The DTO builder.</param>
/// <param name="clock">The clock.</param>
public sealed class CreateStockLotCommandHandler(IRepository<StockLot> lots, IRepository<StockItem> items, StockLotDtoBuilder builder, IDateTimeProvider clock)
    : IRequestHandler<CreateStockLotCommand, StockLotDto>
{
    /// <inheritdoc/>
    public Task<StockLotDto> Handle(CreateStockLotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockLotDto> HandleCoreAsync(CreateStockLotCommand command, CancellationToken cancellationToken)
    {
        var itemId = command.StockItemId.Value!.Value;
        var item = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), itemId);
        var number = command.LotNumber.Value!;
        if (await lots.AnyAsync(l => l.StockItemId == itemId && l.LotNumber == number, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryErrors.LotNumberTaken();
        }

        var lot = new StockLot(itemId, number);
        StockLotApplier.ApplyNew(lot, item, command, DateOnly.FromDateTime(clock.UtcNow));
        await lots.AddAsync(lot, cancellationToken).ConfigureAwait(false);
        return await builder.BuildOneAsync(lot, includeSerials: false, cancellationToken).ConfigureAwait(false);
    }
}
