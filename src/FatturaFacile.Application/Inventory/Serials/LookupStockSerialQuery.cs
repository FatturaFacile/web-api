// <copyright file="LookupStockSerialQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Looks up a serial number by its record or by its serial number text (the legacy "StockSerialController::warrantyLookup"); the
/// record wins when both are sent.
/// </summary>
public sealed record LookupStockSerialQuery : IQuery<StockSerialDto>
{
    /// <summary>
    /// Gets the serial number record.
    /// </summary>
    public Optional<Guid?> Id { get; init; }

    /// <summary>
    /// Gets the serial number text.
    /// </summary>
    public Optional<string?> SerialNumber { get; init; }
}
