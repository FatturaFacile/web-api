// <copyright file="ReleaseStockLotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Releases a lot from quarantine or block (the legacy "StockLotController@release").
/// </summary>
/// <param name="Id">The lot.</param>
public sealed record ReleaseStockLotCommand(Guid Id) : ICommand<StockLotDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the reason, appended to the notes of the lot.
    /// </summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>
    /// Gets a value indicating whether the lots made from this one are released too.
    /// </summary>
    public Optional<bool?> CascadeDownstream { get; init; }
}
