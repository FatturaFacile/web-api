// <copyright file="ReverseInventoryLandedCostCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Reverses an applied landed cost with a reversal document of negative amounts and the mirror entry.
/// </summary>
public sealed record ReverseInventoryLandedCostCommand : ICommand<InventoryLandedCostDocumentDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the document to reverse.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the reason (required, 3 to 500 characters).
    /// </summary>
    public Optional<string?> Reason { get; init; }
}
