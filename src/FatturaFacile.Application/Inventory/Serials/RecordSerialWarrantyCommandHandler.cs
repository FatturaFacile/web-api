// <copyright file="RecordSerialWarrantyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Repairs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Handles <see cref="RecordSerialWarrantyCommand"/> (the legacy "RepairOrderController::recordWarranty").
/// </summary>
/// <param name="serials">The serial numbers.</param>
/// <param name="items">The stock items.</param>
/// <param name="repairs">The repair orders.</param>
/// <param name="clock">The clock.</param>
public sealed class RecordSerialWarrantyCommandHandler(IRepository<StockSerialNumber> serials, IRepository<StockItem> items, IRepository<RepairOrder> repairs, IDateTimeProvider clock)
    : IRequestHandler<RecordSerialWarrantyCommand, SerialWarrantyDto>
{
    /// <inheritdoc/>
    public Task<SerialWarrantyDto> Handle(RecordSerialWarrantyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SerialWarrantyDto> HandleCoreAsync(RecordSerialWarrantyCommand command, CancellationToken cancellationToken)
    {
        var serial = await serials.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockSerialNumber), command.Id);
        serial.RecordSale(
            command.ContactId.Value,
            command.PurchaseDate.HasValue ? command.PurchaseDate.Value : serial.PurchaseDate,
            command.PurchaseValue.HasValue ? command.PurchaseValue.Value : serial.PurchaseValue,
            command.PurchaseCurrency.HasValue ? command.PurchaseCurrency.Value?.ToUpperInvariant() : serial.PurchaseCurrency,
            command.WarrantyTerms.HasValue ? command.WarrantyTerms.Value : serial.WarrantyTerms);
        serial.SetWarranty(command.WarrantyStartDate.Value, command.WarrantyEndDate.Value);
        serials.Update(serial);
        var item = await items.GetByIdAsync(serial.StockItemId, cancellationToken).ConfigureAwait(false);
        var serialId = serial.Id;
        var open = await repairs.CountAsync(r => r.StockSerialNumberId == serialId && r.Status != RepairOrder.Delivered && r.Status != RepairOrder.Cancelled, cancellationToken).ConfigureAwait(false);
        return SerialWarrantyDto.From(serial, item?.Name, RepairWarranty.StatusOf(serial, DateOnly.FromDateTime(clock.UtcNow)), open);
    }
}
