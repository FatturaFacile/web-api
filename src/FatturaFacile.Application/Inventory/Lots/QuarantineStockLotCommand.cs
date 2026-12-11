// <copyright file="QuarantineStockLotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Puts a lot in quarantine (or blocks it), with an optional reason (the legacy "StockLotController@quarantine").
/// </summary>
/// <param name="Id">The lot.</param>
public sealed record QuarantineStockLotCommand(Guid Id) : ICommand<StockLotDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the reason.
    /// </summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>
    /// Gets the target status ("quarantine" by default, or "blocked").
    /// </summary>
    public Optional<string?> ComplianceStatus { get; init; }

    /// <summary>
    /// Gets a value indicating whether the lots made from this one are restricted too.
    /// </summary>
    public Optional<bool?> CascadeDownstream { get; init; }
}
