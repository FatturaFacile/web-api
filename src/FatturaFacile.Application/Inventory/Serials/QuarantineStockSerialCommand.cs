// <copyright file="QuarantineStockSerialCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Puts a serial number in quarantine (the legacy "StockSerialController::quarantine").
/// </summary>
/// <param name="Id">The serial number record.</param>
public sealed record QuarantineStockSerialCommand(Guid Id) : ICommand<StockSerialDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the reason (at most 1000 characters).
    /// </summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>
    /// Gets the target status ("quarantine" by default, or "blocked").
    /// </summary>
    public Optional<string?> ComplianceStatus { get; init; }
}
