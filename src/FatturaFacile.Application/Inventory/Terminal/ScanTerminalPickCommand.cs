// <copyright file="ScanTerminalPickCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// A pick scanned on a handheld terminal (the legacy "WarehouseTerminalController::pick"): the scanned bin, item and lot must be the
/// ones of the pick line, and the line is confirmed with the quantity.
/// </summary>
public sealed record ScanTerminalPickCommand : ICommand<IReadOnlyDictionary<string, object?>>, ITransactionalRequest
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
    /// Gets the pick line (required, one of the tenant).
    /// </summary>
    public Optional<Guid?> PickLineId { get; init; }

    /// <summary>
    /// Gets the scanned item code (required, at most 500 characters).
    /// </summary>
    public Optional<string?> ItemCode { get; init; }

    /// <summary>
    /// Gets the barcode of the bin the goods were taken from (required, at most 100 characters).
    /// </summary>
    public Optional<string?> BinCode { get; init; }

    /// <summary>
    /// Gets the quantity picked (required, not negative).
    /// </summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>
    /// Gets the scanned lot number, which must be the one of the line when the line has a lot (at most 100 characters).
    /// </summary>
    public Optional<string?> LotNumber { get; init; }

    /// <summary>
    /// Gets the barcode of the bin the goods were put in, if they were moved (at most 100 characters).
    /// </summary>
    public Optional<string?> DestinationBinCode { get; init; }
}
