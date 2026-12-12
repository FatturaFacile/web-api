// <copyright file="ScanTerminalReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// A goods receipt scanned on a handheld terminal (the legacy "WarehouseTerminalController::receipt"): the goods enter the scanned bin
/// and the lot is created when new. A GS1-128 code brings the lot and the expiry date with it.
/// </summary>
public sealed record ScanTerminalReceiptCommand : ICommand<IReadOnlyDictionary<string, object?>>, ITransactionalRequest
{
    /// <summary>
    /// Gets the device that scanned (required, at most 100 characters).
    /// </summary>
    public Optional<string?> DeviceId { get; init; }

    /// <summary>
    /// Gets the id the device gave to the scan (required, at most 100 characters); a resend with the same id replays the first answer.
    /// </summary>
    public Optional<string?> ClientScanId { get; init; }

    /// <summary>
    /// Gets the scanned item code (required, at most 500 characters).
    /// </summary>
    public Optional<string?> ItemCode { get; init; }

    /// <summary>
    /// Gets the barcode of the bin the goods go to (required, at most 100 characters).
    /// </summary>
    public Optional<string?> BinCode { get; init; }

    /// <summary>
    /// Gets the quantity received (required, greater than 0).
    /// </summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>
    /// Gets the lot number; the one of the code when missing (at most 100 characters).
    /// </summary>
    public Optional<string?> LotNumber { get; init; }

    /// <summary>
    /// Gets the expiration date; the one of the code, else the shelf life of the item, when missing.
    /// </summary>
    public Optional<DateOnly?> ExpirationDate { get; init; }

    /// <summary>
    /// Gets the serial number of the unit (at most 100 characters); a serialized item is received one unit at a time with it.
    /// </summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>
    /// Gets the purchase receipt the goods come from, if any.
    /// </summary>
    public Optional<Guid?> PurchaseReceiptId { get; init; }
}
