// <copyright file="BlockStockSerialCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// The one-click precautionary block (or quarantine) of a serial number, with a required reason (the legacy "StockSerialController::block").
/// </summary>
/// <param name="Id">The serial number record.</param>
public sealed record BlockStockSerialCommand(Guid Id) : ICommand<StockSerialDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the reason (3 to 1000 characters).
    /// </summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>
    /// Gets the target status ("blocked" by default, or "quarantine").
    /// </summary>
    public Optional<string?> ComplianceStatus { get; init; }

    /// <summary>
    /// Gets the "cascade_downstream" flag; a serial number has nothing downstream, so it only has to be a boolean.
    /// </summary>
    public Optional<bool?> CascadeDownstream { get; init; }
}
