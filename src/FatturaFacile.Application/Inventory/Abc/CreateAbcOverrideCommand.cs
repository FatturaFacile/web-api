// <copyright file="CreateAbcOverrideCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// Sets the ABC class of a stock item by hand (or releases its manual class) and records the decision. Only a manager may do it.
/// </summary>
public sealed record CreateAbcOverrideCommand : ICommand<AbcOverrideDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the stock item (required, one of the tenant).
    /// </summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>
    /// Gets the class "A", "B" or "C", or null to release the manual class; the field must be present.
    /// </summary>
    public Optional<string?> AbcClass { get; init; }

    /// <summary>
    /// Gets the reason (required, at most 500 characters).
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
