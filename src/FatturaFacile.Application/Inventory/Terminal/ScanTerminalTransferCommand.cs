// <copyright file="ScanTerminalTransferCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// A transfer scanned on a handheld terminal (the legacy "WarehouseTerminalController::transfer"): stock moves between two scanned
/// bins, inside a warehouse or towards a transit area.
/// </summary>
public sealed record ScanTerminalTransferCommand : ICommand<IReadOnlyDictionary<string, object?>>, ITransactionalRequest
{
    /// <summary>
    /// Gets the device that scanned (required, at most 100 characters).
    /// </summary>
    public Optional<string?> DeviceId { get; init; }

    /// <summary>
    /// Gets the id the device gave to the scan (required, at most 100 characters).
    /// </summary>
    public Optional<string?> ClientScanId { get; init; }

    /// <summary>
    /// Gets the scanned item code (required, at most 500 characters).
    /// </summary>
    public Optional<string?> ItemCode { get; init; }

    /// <summary>
    /// Gets the barcode of the bin the goods leave (required, at most 100 characters).
    /// </summary>
    public Optional<string?> FromBinCode { get; init; }

    /// <summary>
    /// Gets the barcode of the bin the goods go to (required, at most 100 characters).
    /// </summary>
    public Optional<string?> ToBinCode { get; init; }

    /// <summary>
    /// Gets the quantity moved (required, greater than 0).
    /// </summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>
    /// Gets the lot number; the one of the code when missing (at most 100 characters).
    /// </summary>
    public Optional<string?> LotNumber { get; init; }
}
