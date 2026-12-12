// <copyright file="UpdateValuationCategoryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Changes the valuation method and the ledger accounts of an item category (the legacy "InventoryValuationConfigController::updateCategory").
/// An account that is not sent stays as it is.
/// </summary>
/// <param name="Id">The category.</param>
public sealed record UpdateValuationCategoryCommand(Guid Id) : ICommand<ValuationCategoryDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the valuation method.
    /// </summary>
    public Optional<string?> ValuationMethod { get; init; }

    /// <summary>
    /// Gets the inventory ledger account.
    /// </summary>
    public Optional<Guid?> InventoryAccountId { get; init; }

    /// <summary>
    /// Gets the cost of goods sold ledger account.
    /// </summary>
    public Optional<Guid?> CogsAccountId { get; init; }

    /// <summary>
    /// Gets the purchase price variance ledger account.
    /// </summary>
    public Optional<Guid?> PpvAccountId { get; init; }

    /// <summary>
    /// Gets the landed cost clearing ledger account.
    /// </summary>
    public Optional<Guid?> LandedCostClearingAccountId { get; init; }
}
