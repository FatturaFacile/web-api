// <copyright file="ScanTerminalPickCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// Handles <see cref="ScanTerminalPickCommand"/> (the legacy "WarehouseTerminalService::pick"): checks the scanned bin, item and lot
/// against the pick line and confirms the line through <see cref="ConfirmPickLineCommand"/>.
/// </summary>
/// <param name="runner">The runner that applies a scan once.</param>
/// <param name="resolver">The resolver of the scanned codes.</param>
/// <param name="pickLines">The pick lines.</param>
/// <param name="lots">The stock lots.</param>
/// <param name="sender">The mediator.</param>
public sealed class ScanTerminalPickCommandHandler(
    TerminalScanRunner runner,
    TerminalCodeResolver resolver,
    IRepository<StockPickLine> pickLines,
    IRepository<StockLot> lots,
    ISender sender)
    : IRequestHandler<ScanTerminalPickCommand, IReadOnlyDictionary<string, object?>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(ScanTerminalPickCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, object?> Payload(ScanTerminalPickCommand command) =>
        new(StringComparer.Ordinal)
        {
            ["device_id"] = command.DeviceId.Value,
            ["client_scan_id"] = command.ClientScanId.Value,
            ["pick_line_id"] = command.PickLineId.Value,
            ["item_code"] = command.ItemCode.Value,
            ["bin_code"] = command.BinCode.Value,
            ["quantity"] = command.Quantity.Value,
            ["lot_number"] = command.LotNumber.Value,
            ["destination_bin_code"] = command.DestinationBinCode.Value,
        };

    private Task<IReadOnlyDictionary<string, object?>> HandleCoreAsync(ScanTerminalPickCommand command, CancellationToken cancellationToken) =>
        runner.RunAsync(
            StockTerminalScan.Pick,
            command.DeviceId.Value!,
            command.ClientScanId.Value!,
            Payload(command),
            _ => PickAsync(command, cancellationToken),
            cancellationToken);

    private async Task<IReadOnlyDictionary<string, object?>> PickAsync(ScanTerminalPickCommand command, CancellationToken cancellationToken)
    {
        var lineId = command.PickLineId.Value!.Value;
        var line = await pickLines.GetByIdAsync(lineId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockPickLine), lineId);
        var bin = await resolver.BinAsync("bin_code", command.BinCode.Value!, cancellationToken).ConfigureAwait(false);
        var scanned = await resolver.ItemAsync(command.ItemCode.Value!, cancellationToken).ConfigureAwait(false);
        if (bin.Id != line.WarehouseBinId)
        {
            throw InventoryTerminalErrors.PickBin();
        }

        if (scanned.Item.Id != line.StockItemId)
        {
            throw InventoryTerminalErrors.PickItem();
        }

        if (!string.IsNullOrEmpty(command.LotNumber.Value) && line.LotId is { } lotId)
        {
            var lot = await lots.GetByIdAsync(lotId, cancellationToken).ConfigureAwait(false);
            if (!string.Equals(lot?.LotNumber, command.LotNumber.Value, StringComparison.Ordinal))
            {
                throw InventoryTerminalErrors.PickLot();
            }
        }

        Guid? destinationId = null;
        if (!string.IsNullOrEmpty(command.DestinationBinCode.Value))
        {
            destinationId = (await resolver.BinAsync("destination_bin_code", command.DestinationBinCode.Value, cancellationToken).ConfigureAwait(false)).Id;
        }

        var confirm = new ConfirmPickLineCommand(line.StockPickListId, line.Id)
        {
            Quantity = new Optional<decimal?>(command.Quantity.Value),
            DestinationBinId = new Optional<Guid?>(destinationId),
        };
        var picked = await sender.Send(confirm, cancellationToken).ConfigureAwait(false);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["pick_line_id"] = picked.Id,
            ["status"] = picked.Status,
            ["quantity_picked"] = picked.QuantityPicked.ToString("0.0000", CultureInfo.InvariantCulture),
        };
    }
}
