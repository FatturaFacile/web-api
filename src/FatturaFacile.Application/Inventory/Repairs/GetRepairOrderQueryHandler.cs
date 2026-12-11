// <copyright file="GetRepairOrderQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Repairs;

/// <summary>
/// Handles <see cref="GetRepairOrderQuery"/> (the legacy "RepairOrderController::show").
/// </summary>
/// <param name="repairs">The repair orders.</param>
/// <param name="lines">The spare parts.</param>
/// <param name="serials">The serial numbers.</param>
public sealed class GetRepairOrderQueryHandler(IRepository<RepairOrder> repairs, IRepository<RepairOrderLine> lines, IRepository<StockSerialNumber> serials)
    : IRequestHandler<GetRepairOrderQuery, RepairOrderDto>
{
    /// <inheritdoc/>
    public Task<RepairOrderDto> Handle(GetRepairOrderQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RepairOrderDto> HandleCoreAsync(GetRepairOrderQuery request, CancellationToken cancellationToken)
    {
        var repair = await repairs.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(RepairOrder), request.Id);
        var repairId = repair.Id;
        var parts = await lines.ListAsync(l => l.RepairOrderId == repairId, cancellationToken).ConfigureAwait(false);
        var serial = await serials.GetByIdAsync(repair.StockSerialNumberId, cancellationToken).ConfigureAwait(false);
        return RepairOrderDto.From(
            repair,
            [.. parts.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id).Select(RepairOrderLineDto.From)],
            serial is null ? null : new RepairSerialRefDto(serial.Id, serial.SerialNumber, serial.Status));
    }
}
