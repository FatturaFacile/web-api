// <copyright file="OpenRepairOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Handles <see cref="OpenRepairOrderCommand"/> (the legacy "RepairOrderService::open"): the repair starts as "received" and the serial
/// number goes "in_repair".
/// </summary>
/// <param name="repairs">The repair orders.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="clock">The clock.</param>
public sealed class OpenRepairOrderCommandHandler(IRepository<RepairOrder> repairs, IRepository<StockSerialNumber> serials, IDateTimeProvider clock)
    : IRequestHandler<OpenRepairOrderCommand, RepairOrderDto>
{
    /// <inheritdoc/>
    public Task<RepairOrderDto> Handle(OpenRepairOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RepairOrderDto> HandleCoreAsync(OpenRepairOrderCommand command, CancellationToken cancellationToken)
    {
        var serialId = command.StockSerialNumberId.Value!.Value;
        var serial = await serials.GetByIdAsync(serialId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockSerialNumber), serialId);
        var contactId = command.ContactId.Value ?? serial.ContactId ?? throw InventoryRepairErrors.WithoutCustomer();
        var now = clock.UtcNow;
        var number = $"REP-{now.ToString("yyyyMMdd", CultureInfo.InvariantCulture)}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";
        var repair = new RepairOrder(number, serial.Id, serial.StockItemId, contactId, command.FaultDescription.Value!, now);
        var covered = string.Equals(RepairWarranty.StatusOf(serial, DateOnly.FromDateTime(now)).Status, RepairWarranty.Active, StringComparison.Ordinal);
        repair.Intake(serial.PurchaseValue, serial.PurchaseCurrency, covered);
        await repairs.AddAsync(repair, cancellationToken).ConfigureAwait(false);
        serial.SetStatus(StockSerialNumber.InRepair);
        serials.Update(serial);
        return RepairOrderDto.From(repair);
    }
}
