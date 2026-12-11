// <copyright file="UpdatePutawayRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Changes a putaway rule (the legacy "PutawayController::update", a manager decision): a field that is not sent stays as it is.
/// </summary>
/// <param name="Id">The rule.</param>
public sealed record UpdatePutawayRuleCommand(Guid Id) : ICommand<PutawayRuleDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the warehouse.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the item the rule is limited to.
    /// </summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>
    /// Gets the item category the rule is limited to.
    /// </summary>
    public Optional<Guid?> CategoryId { get; init; }

    /// <summary>
    /// Gets the zone the stock goes to.
    /// </summary>
    public Optional<Guid?> TargetZoneId { get; init; }

    /// <summary>
    /// Gets the bin the stock goes to.
    /// </summary>
    public Optional<Guid?> TargetBinId { get; init; }

    /// <summary>
    /// Gets the bin type the stock goes to.
    /// </summary>
    public Optional<string?> BinType { get; init; }

    /// <summary>
    /// Gets the ABC class the rule is limited to.
    /// </summary>
    public Optional<string?> AbcClass { get; init; }

    /// <summary>
    /// Gets the temperature control the rule is limited to.
    /// </summary>
    public Optional<string?> TemperatureControl { get; init; }

    /// <summary>
    /// Gets the packaging unit the rule is limited to.
    /// </summary>
    public Optional<string?> PackagingUnit { get; init; }

    /// <summary>
    /// Gets the strategy that ranks the candidate bins.
    /// </summary>
    public Optional<string?> Strategy { get; init; }

    /// <summary>
    /// Gets the priority (lower first).
    /// </summary>
    public Optional<int?> Priority { get; init; }

    /// <summary>
    /// Gets a value indicating whether the rule directs putaway.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }
}
