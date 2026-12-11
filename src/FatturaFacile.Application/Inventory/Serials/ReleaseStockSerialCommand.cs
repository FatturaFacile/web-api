// <copyright file="ReleaseStockSerialCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Releases a serial number from quarantine or block (the legacy "StockSerialController::release").
/// </summary>
/// <param name="Id">The serial number record.</param>
public sealed record ReleaseStockSerialCommand(Guid Id) : ICommand<StockSerialDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the reason (at most 1000 characters), appended to the notes of the serial number.
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
