// <copyright file="ScanTerminalTransferCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using MediatR;

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// Handles <see cref="ScanTerminalTransferCommand"/> (the legacy "WarehouseTerminalService::transfer"): moves the stock between the two
/// scanned bins as an internal transfer. A restricted lot only goes to a quarantine or scrap area.
/// </summary>
/// <param name="runner">The runner that applies a scan once.</param>
/// <param name="resolver">The resolver of the scanned codes.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="executor">The stock transfer executor.</param>
/// <param name="clock">The clock.</param>
public sealed class ScanTerminalTransferCommandHandler(
    TerminalScanRunner runner,
    TerminalCodeResolver resolver,
    BinLocator locator,
    StockTransferExecutor executor,
    IDateTimeProvider clock)
    : IRequestHandler<ScanTerminalTransferCommand, IReadOnlyDictionary<string, object?>>
{
    private static readonly string[] QuarantineZones = ["quarantine", "scrap_expired"];

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(ScanTerminalTransferCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, object?> Payload(ScanTerminalTransferCommand command) =>
        new(StringComparer.Ordinal)
        {
            ["device_id"] = command.DeviceId.Value,
            ["client_scan_id"] = command.ClientScanId.Value,
            ["item_code"] = command.ItemCode.Value,
            ["from_bin_code"] = command.FromBinCode.Value,
            ["to_bin_code"] = command.ToBinCode.Value,
            ["quantity"] = command.Quantity.Value,
            ["lot_number"] = command.LotNumber.Value,
        };

    private Task<IReadOnlyDictionary<string, object?>> HandleCoreAsync(ScanTerminalTransferCommand command, CancellationToken cancellationToken) =>
        runner.RunAsync(
            StockTerminalScan.Transfer,
            command.DeviceId.Value!,
            command.ClientScanId.Value!,
            Payload(command),
            scanId => TransferAsync(command, scanId, cancellationToken),
            cancellationToken);

    private async Task<IReadOnlyDictionary<string, object?>> TransferAsync(ScanTerminalTransferCommand command, Guid scanId, CancellationToken cancellationToken)
    {
        var scanned = await resolver.ItemAsync(command.ItemCode.Value!, cancellationToken).ConfigureAwait(false);
        var from = await resolver.BinAsync("from_bin_code", command.FromBinCode.Value!, cancellationToken).ConfigureAwait(false);
        var to = await resolver.BinAsync("to_bin_code", command.ToBinCode.Value!, cancellationToken).ConfigureAwait(false);
        var item = scanned.Item;
        var lotNumber = command.LotNumber.Value ?? scanned.LotNumber;
        var lot = lotNumber is null ? null : await resolver.LotAsync(item, lotNumber, cancellationToken).ConfigureAwait(false);
        var located = await locator.LocateAsync([from.Id, to.Id], cancellationToken).ConfigureAwait(false);
        if (!located.TryGetValue(from.Id, out var origin))
        {
            throw InventoryTerminalErrors.Location("from_bin_code", from.Barcode);
        }

        if (!located.TryGetValue(to.Id, out var target))
        {
            throw InventoryTerminalErrors.Location("to_bin_code", to.Barcode);
        }

        if (lot is not null)
        {
            var status = lot.EffectiveComplianceStatus(DateOnly.FromDateTime(clock.UtcNow));
            var quarantineArea = QuarantineZones.Contains(target.ZoneType, StringComparer.Ordinal) || QuarantineZones.Contains(to.BinType, StringComparer.Ordinal);
            if ((lot.IsQuarantined || StockLot.RestrictedStatuses.Contains(status, StringComparer.Ordinal)) && !quarantineArea)
            {
                throw InventoryErrors.RestrictedLot(lot.LotNumber, status);
            }
        }

        var transfer = new StockTransfer(
            item,
            from,
            to,
            origin.WarehouseId,
            InventoryMath.Quantity(command.Quantity.Value!.Value),
            lot?.Id,
            UnitCost: 0m,
            StockMovement.InternalTransfer,
            ScanTerminalReceiptCommandHandler.ScanDocumentType,
            scanId,
            Notes: null);
        var movement = await executor.ExecuteAsync(transfer, cancellationToken).ConfigureAwait(false);
        return new Dictionary<string, object?>(StringComparer.Ordinal) { ["movement_id"] = movement.Id };
    }
}
