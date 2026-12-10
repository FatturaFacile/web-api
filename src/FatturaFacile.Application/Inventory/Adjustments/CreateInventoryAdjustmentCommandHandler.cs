// <copyright file="CreateInventoryAdjustmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Inventory.Adjustments;

/// <summary>
/// Handles <see cref="CreateInventoryAdjustmentCommand"/> (the legacy "CreateInventoryAdjustmentAction"): numbers the adjustment,
/// stores it with its lines and, when it is worth no more than the approval threshold, approves it and posts the lines at once.
/// An adjustment above the threshold waits for a manager (there is no workflow engine here: the approval is manual).
/// </summary>
/// <param name="adjustments">The adjustments.</param>
/// <param name="lines">The adjustment lines.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="poster">The adjustment poster.</param>
/// <param name="sequence">The document numbering.</param>
/// <param name="access">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="options">The inventory settings.</param>
public sealed class CreateInventoryAdjustmentCommandHandler(
    IRepository<InventoryAdjustment> adjustments,
    IRepository<InventoryAdjustmentLine> lines,
    IRepository<Warehouse> warehouses,
    InventoryAdjustmentPoster poster,
    IDocumentSequence sequence,
    InventoryManagerAccess access,
    IDateTimeProvider clock,
    IOptions<InventoryOptions> options)
    : IRequestHandler<CreateInventoryAdjustmentCommand, InventoryAdjustmentDto>
{
    /// <inheritdoc/>
    public Task<InventoryAdjustmentDto> Handle(CreateInventoryAdjustmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryAdjustmentDto> HandleCoreAsync(CreateInventoryAdjustmentCommand command, CancellationToken cancellationToken)
    {
        var warehouseId = command.WarehouseId.Value!.Value;
        var warehouse = await warehouses.GetByIdAsync(warehouseId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Warehouse), warehouseId);
        var inputs = command.Lines.Value!;
        await poster.AssertBinsOfWarehouseAsync(warehouseId, inputs.Select(l => l.WarehouseBinId.Value!.Value), cancellationToken).ConfigureAwait(false);

        var now = clock.UtcNow;
        var number = (await sequence.NextAsync(DocumentTypes.InventoryAdjustment, now.Year, cancellationToken).ConfigureAwait(false)).Number;
        var userId = access.UserId;
        var adjustment = new InventoryAdjustment(warehouseId, number, command.Reason.Value!, userId);
        adjustment.AssignCompany(warehouse.CompanyId);
        var rows = inputs
            .Select(l => new InventoryAdjustmentLine(
                adjustment.Id,
                l.StockItemId.Value!.Value,
                l.WarehouseBinId.Value!.Value,
                InventoryMath.Quantity(l.QuantityDelta.Value!.Value),
                InventoryMath.Quantity(l.UnitCost.Value!.Value),
                l.LotId.Value))
            .ToList();
        var net = InventoryAdjustmentPoster.NetValue(rows);
        adjustment.SetValue(net, command.Notes.Value);
        var requiresApproval = Math.Abs(net) > options.Value.AdjustmentApprovalThreshold;
        if (requiresApproval)
        {
            adjustment.SubmitForApproval();
        }
        else
        {
            adjustment.Approve(userId, now);
        }

        await adjustments.AddAsync(adjustment, cancellationToken).ConfigureAwait(false);
        foreach (var row in rows)
        {
            await lines.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        if (!requiresApproval)
        {
            await poster.PostAsync(adjustment, rows, userId, cancellationToken).ConfigureAwait(false);
        }

        return InventoryAdjustmentDto.From(adjustment, warehouse: null);
    }
}
