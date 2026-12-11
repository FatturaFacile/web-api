// <copyright file="CalculatePackingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// Plans cartons, pallets, weights and volume from the packaging data of items, without changing anything.
/// </summary>
public sealed record CalculatePackingQuery : IQuery<PackingPlanDto>
{
    /// <summary>
    /// Gets the items to pack (required, at least one).
    /// </summary>
    public Optional<IReadOnlyList<PackingLineInput>?> Items { get; init; }
}
