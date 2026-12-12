// <copyright file="UpdateValuationItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Changes the valuation method, the standard cost, the weight and the volume of an item (the legacy
/// "InventoryValuationConfigController::updateItem"). A field that is not sent stays as it is; a null method makes the item follow its category.
/// </summary>
/// <param name="Id">The item.</param>
public sealed record UpdateValuationItemCommand(Guid Id) : ICommand<ValuationItemDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the valuation method of the item itself.
    /// </summary>
    public Optional<string?> ValuationMethod { get; init; }

    /// <summary>
    /// Gets the standard cost.
    /// </summary>
    public Optional<decimal?> StandardCost { get; init; }

    /// <summary>
    /// Gets the gross weight of a unit in kilograms.
    /// </summary>
    public Optional<decimal?> WeightKg { get; init; }

    /// <summary>
    /// Gets the volume of a unit in cubic metres.
    /// </summary>
    public Optional<decimal?> VolumeM3 { get; init; }

    /// <summary>
    /// Gets whether the stock on hand is revalued when the effective method or, for standard cost, the standard cost changes (true when
    /// not sent).
    /// </summary>
    public Optional<bool?> RevalueOnChange { get; init; }
}
