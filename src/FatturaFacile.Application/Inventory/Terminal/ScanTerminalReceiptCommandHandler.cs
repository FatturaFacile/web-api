// <copyright file="ScanTerminalReceiptCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// Handles <see cref="ScanTerminalReceiptCommand"/> (the legacy "WarehouseTerminalService::receive"): books the goods into the scanned
/// bin as a goods receipt movement, creating the lot when new and the serial number of a serialized unit.
/// </summary>
/// <param name="runner">The runner that applies a scan once.</param>
/// <param name="resolver">The resolver of the scanned codes.</param>
/// <param name="lots">The stock lots.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="poster">The stock ledger poster.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class ScanTerminalReceiptCommandHandler(
    TerminalScanRunner runner,
    TerminalCodeResolver resolver,
    IRepository<StockLot> lots,
    IRepository<StockSerialNumber> serials,
    BinLocator locator,
    StockLedgerPoster poster,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
    : IRequestHandler<ScanTerminalReceiptCommand, IReadOnlyDictionary<string, object?>>
{
    /// <summary>
    /// The type of the document a receipt without purchase receipt refers to.
    /// </summary>
    public const string ScanDocumentType = "stock_terminal_scans";

    /// <summary>
    /// The type of the document a receipt of a purchase receipt refers to.
    /// </summary>
    public const string PurchaseReceiptDocumentType = "purchase_receipts";

    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(ScanTerminalReceiptCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, object?> Payload(ScanTerminalReceiptCommand command) =>
        new(StringComparer.Ordinal)
        {
            ["device_id"] = command.DeviceId.Value,
            ["client_scan_id"] = command.ClientScanId.Value,
            ["item_code"] = command.ItemCode.Value,
            ["bin_code"] = command.BinCode.Value,
            ["quantity"] = command.Quantity.Value,
            ["lot_number"] = command.LotNumber.Value,
            ["expiration_date"] = command.ExpirationDate.Value?.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
            ["serial_number"] = command.SerialNumber.Value,
            ["purchase_receipt_id"] = command.PurchaseReceiptId.Value,
        };

    private Task<IReadOnlyDictionary<string, object?>> HandleCoreAsync(ScanTerminalReceiptCommand command, CancellationToken cancellationToken) =>
        runner.RunAsync(
            StockTerminalScan.Receipt,
            command.DeviceId.Value!,
            command.ClientScanId.Value!,
            Payload(command),
            scanId => ReceiveAsync(command, scanId, cancellationToken),
            cancellationToken);

    private async Task<IReadOnlyDictionary<string, object?>> ReceiveAsync(ScanTerminalReceiptCommand command, Guid scanId, CancellationToken cancellationToken)
    {
        var scanned = await resolver.ItemAsync(command.ItemCode.Value!, cancellationToken).ConfigureAwait(false);
        var bin = await resolver.BinAsync("bin_code", command.BinCode.Value!, cancellationToken).ConfigureAwait(false);
        var item = scanned.Item;
        var quantity = InventoryMath.Quantity(command.Quantity.Value!.Value);
        var serial = command.SerialNumber.Value;
        var lot = await ReceiptLotAsync(item, command.LotNumber.Value ?? scanned.LotNumber, command.ExpirationDate.Value ?? scanned.Expiry, cancellationToken).ConfigureAwait(false);
        if (string.Equals(item.TrackingType, StockItem.TrackingSerial, StringComparison.Ordinal) && (string.IsNullOrEmpty(serial) || quantity != 1m))
        {
            throw InventoryTerminalErrors.SerialByOne();
        }

        var located = await locator.LocateAsync([bin.Id], cancellationToken).ConfigureAwait(false);
        var warehouseId = located.TryGetValue(bin.Id, out var place) ? place.WarehouseId : throw InventoryTerminalErrors.Location("bin_code", bin.Barcode);
        var purchaseReceiptId = command.PurchaseReceiptId.Value;
        var posting = new StockPosting(
            item,
            bin.Id,
            bin.Barcode,
            warehouseId,
            quantity,
            UnitCost: 0m,
            lot?.Id,
            purchaseReceiptId is null ? ScanDocumentType : PurchaseReceiptDocumentType,
            purchaseReceiptId ?? scanId,
            Notes: null,
            StockMovement.GoodsReceiptIn);
        var movement = await poster.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        if (!string.IsNullOrEmpty(serial))
        {
            await AddSerialAsync(item, serial, bin.Id, lot?.Id, cancellationToken).ConfigureAwait(false);
        }

        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["movement_id"] = movement.Id,
            ["stock_item_id"] = item.Id,
            ["lot_id"] = lot?.Id,
            ["warehouse_bin_id"] = bin.Id,
        };
    }

    private async Task AddSerialAsync(StockItem item, string serial, Guid binId, Guid? lotId, CancellationToken cancellationToken)
    {
        var itemId = item.Id;
        if (await serials.AnyAsync(s => s.StockItemId == itemId && s.SerialNumber == serial, cancellationToken).ConfigureAwait(false))
        {
            throw InventorySerialErrors.SerialTaken();
        }

        var row = new StockSerialNumber(itemId, serial);
        row.Place(StockSerialNumber.InStock, binId, lotId);
        await serials.AddAsync(row, cancellationToken).ConfigureAwait(false);
    }

    private async Task<StockLot?> ReceiptLotAsync(StockItem item, string? lotNumber, DateOnly? expiry, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(lotNumber))
        {
            return string.Equals(item.TrackingType, StockItem.TrackingLot, StringComparison.Ordinal) ? throw InventoryTerminalErrors.MissingLot(item.Sku) : null;
        }

        var itemId = item.Id;
        var existing = (await lots.ListAsync(l => l.StockItemId == itemId && l.LotNumber == lotNumber, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null)
        {
            return existing;
        }

        var now = clock.UtcNow;
        var today = DateOnly.FromDateTime(now);
        var lot = new StockLot(itemId, lotNumber);
        lot.AssignCompany(item.CompanyId);
        lot.SetOrigin(item.ProductId, supplierId: null, StockLot.LevelRawMaterial, serialOrSscc: null);
        lot.SetDates(supplierLotNumber: null, manufacturingDate: null, expiry ?? (item.ShelfLifeDays is { } days ? today.AddDays(days) : null), bestBeforeDate: null, now);
        await lots.AddAsync(lot, cancellationToken).ConfigureAwait(false);
        return lot;
    }
}
