// <copyright file="CreateStockSerialCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Handles <see cref="CreateStockSerialCommand"/> (the legacy "StockSerialController::store").
/// </summary>
/// <param name="serials">The serial numbers.</param>
/// <param name="items">The stock items.</param>
/// <param name="applier">The serial number field applier.</param>
/// <param name="builder">The DTO builder.</param>
public sealed class CreateStockSerialCommandHandler(IRepository<StockSerialNumber> serials, IRepository<StockItem> items, StockSerialApplier applier, StockSerialDtoBuilder builder)
    : IRequestHandler<CreateStockSerialCommand, StockSerialDto>
{
    /// <inheritdoc/>
    public Task<StockSerialDto> Handle(CreateStockSerialCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StockSerialDto> HandleCoreAsync(CreateStockSerialCommand command, CancellationToken cancellationToken)
    {
        var itemId = command.StockItemId.Value!.Value;
        var text = command.SerialNumber.Value!;
        _ = await items.GetByIdAsync(itemId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), itemId);
        if (await serials.AnyAsync(s => s.StockItemId == itemId && s.SerialNumber == text, cancellationToken).ConfigureAwait(false))
        {
            throw InventorySerialErrors.SerialTaken();
        }

        var serial = new StockSerialNumber(itemId, text);
        applier.Apply(serial, command);
        serial.SetPurchase(command.PurchaseDate.Value, command.PurchaseValue.Value, command.PurchaseCurrency.Value?.ToUpperInvariant());
        await serials.AddAsync(serial, cancellationToken).ConfigureAwait(false);
        return await builder.BuildOneAsync(serial, cancellationToken).ConfigureAwait(false);
    }
}
