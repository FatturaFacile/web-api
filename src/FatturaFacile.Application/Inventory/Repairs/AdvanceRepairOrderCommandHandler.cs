// <copyright file="AdvanceRepairOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Handles <see cref="AdvanceRepairOrderCommand"/> (the legacy "RepairOrderService::advance"): a repair follows the steps received,
/// diagnosing, waiting for parts or repairing, ready and delivered, and can be cancelled before it is ready. A delivered or cancelled
/// repair hands the serial number back as "delivered".
/// </summary>
/// <param name="repairs">The repair orders.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="clock">The clock.</param>
public sealed class AdvanceRepairOrderCommandHandler(IRepository<RepairOrder> repairs, IRepository<StockSerialNumber> serials, IDateTimeProvider clock)
    : IRequestHandler<AdvanceRepairOrderCommand, RepairOrderDto>
{
    /// <inheritdoc/>
    public Task<RepairOrderDto> Handle(AdvanceRepairOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RepairOrderDto> HandleCoreAsync(AdvanceRepairOrderCommand command, CancellationToken cancellationToken)
    {
        var repair = await repairs.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(RepairOrder), command.Id);
        var target = command.Status.Value!;
        if (!repair.CanMoveTo(target))
        {
            throw InventoryRepairErrors.TransitionNotAllowed(repair.Status, target);
        }

        repair.Advance(target, command.Diagnosis.Value, command.Resolution.Value, command.LabourAmount.Value, clock.UtcNow);
        repairs.Update(repair);
        if (RepairOrder.Finished.Contains(target, StringComparer.Ordinal)
            && await serials.GetByIdAsync(repair.StockSerialNumberId, cancellationToken).ConfigureAwait(false) is { } serial)
        {
            serial.SetStatus(StockSerialNumber.Delivered);
            serials.Update(serial);
        }

        return RepairOrderDto.From(repair);
    }
}
