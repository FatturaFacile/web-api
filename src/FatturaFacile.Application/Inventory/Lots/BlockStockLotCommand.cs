// <copyright file="BlockStockLotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// The one-click precautionary block (or quarantine) of a lot, with a required reason (the legacy "StockLotController@block").
/// </summary>
/// <param name="Id">The lot.</param>
public sealed record BlockStockLotCommand(Guid Id) : ICommand<StockLotDto>, ITransactionalRequest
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
    /// Gets a value indicating whether the lots made from this one are blocked too.
    /// </summary>
    public Optional<bool?> CascadeDownstream { get; init; }
}
