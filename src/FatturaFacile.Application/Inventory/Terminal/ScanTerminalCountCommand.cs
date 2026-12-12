// <copyright file="ScanTerminalCountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// A stocktake count scanned on a handheld terminal (the legacy "WarehouseTerminalController::count"): records the counted quantity on
/// an open count session, adding a line for goods found where none were expected.
/// </summary>
public sealed record ScanTerminalCountCommand : ICommand<IReadOnlyDictionary<string, object?>>, ITransactionalRequest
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
    /// Gets the count session (required, one of the tenant).
    /// </summary>
    public Optional<Guid?> SessionId { get; init; }

    /// <summary>
    /// Gets the scanned item code (required, at most 500 characters).
    /// </summary>
    public Optional<string?> ItemCode { get; init; }

    /// <summary>
    /// Gets the barcode of the bin that was counted (required, at most 100 characters).
    /// </summary>
    public Optional<string?> BinCode { get; init; }

    /// <summary>
    /// Gets the quantity found (required, not negative).
    /// </summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>
    /// Gets the lot number; the one of the code when missing (at most 100 characters).
    /// </summary>
    public Optional<string?> LotNumber { get; init; }
}
