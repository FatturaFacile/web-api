// <copyright file="LookupWarrantyQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Handles <see cref="LookupWarrantyQuery"/> (the legacy "RepairOrderController::lookup").
/// </summary>
/// <param name="serials">The serial numbers.</param>
/// <param name="items">The stock items.</param>
/// <param name="repairs">The repair orders.</param>
/// <param name="clock">The clock.</param>
public sealed class LookupWarrantyQueryHandler(IRepository<StockSerialNumber> serials, IRepository<StockItem> items, IRepository<RepairOrder> repairs, IDateTimeProvider clock)
    : IRequestHandler<LookupWarrantyQuery, SerialWarrantyDto>
{
    /// <inheritdoc/>
    public Task<SerialWarrantyDto> Handle(LookupWarrantyQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SerialWarrantyDto> HandleCoreAsync(LookupWarrantyQuery request, CancellationToken cancellationToken)
    {
        var text = request.SerialNumber.Value!;
        var serial = (await serials.ListAsync(s => s.SerialNumber == text, cancellationToken).ConfigureAwait(false)).OrderBy(s => s.Id).FirstOrDefault()
            ?? throw EntityNotFoundException.For(nameof(StockSerialNumber), text);
        var item = await items.GetByIdAsync(serial.StockItemId, cancellationToken).ConfigureAwait(false);
        var serialId = serial.Id;
        var open = await repairs.CountAsync(r => r.StockSerialNumberId == serialId && r.Status != RepairOrder.Delivered && r.Status != RepairOrder.Cancelled, cancellationToken).ConfigureAwait(false);
        return SerialWarrantyDto.From(serial, item?.Name, RepairWarranty.StatusOf(serial, DateOnly.FromDateTime(clock.UtcNow)), open);
    }
}
