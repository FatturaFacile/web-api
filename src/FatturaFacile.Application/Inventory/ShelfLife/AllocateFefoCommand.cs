// <copyright file="AllocateFefoCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Plans, and on request executes, the first-expired-first-out allocation of a sales order, of an existing pick list or of a list of
/// items (the legacy "FefoAllocationService::allocate"). Simulating only reports the plan; executing holds the stock and writes the pick
/// list, after the holds of the order (or the pending stops of the list) were given back, so the minimum residual shelf life of the
/// customer applies to the whole quantity.
/// </summary>
public sealed record AllocateFefoCommand : ICommand<FefoAllocationDto>, ITransactionalRequest
{
    /// <summary>
    /// The mode that only reports the plan.
    /// </summary>
    public const string Simulate = "simulate";

    /// <summary>
    /// The mode that holds the stock and writes the pick list.
    /// </summary>
    public const string Execute = "execute";

    /// <summary>
    /// Gets the warehouse to pick from.
    /// </summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>
    /// Gets the mode: "simulate" (the default) or "execute".
    /// </summary>
    public Optional<string?> Mode { get; init; }

    /// <summary>
    /// Gets the sales order to allocate.
    /// </summary>
    public Optional<Guid?> SalesOrderId { get; init; }

    /// <summary>
    /// Gets the pick list whose pending stops are planned again.
    /// </summary>
    public Optional<Guid?> PickListId { get; init; }

    /// <summary>
    /// Gets the items to allocate when neither a sales order nor a pick list is named.
    /// </summary>
    public Optional<IReadOnlyList<FefoItemInput>?> Items { get; init; }

    /// <summary>
    /// Gets the customer whose shelf-life agreement applies; the customer of the order when missing.
    /// </summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>
    /// Gets the sales channel whose shelf-life agreement applies.
    /// </summary>
    public Optional<string?> SalesChannel { get; init; }

    /// <summary>
    /// Gets the day the residual shelf life is measured at; today when missing.
    /// </summary>
    public Optional<DateOnly?> ReferenceDate { get; init; }

    /// <summary>
    /// Gets the picker of the new pick list.
    /// </summary>
    public Optional<Guid?> AssignedPickerUserId { get; init; }
}
