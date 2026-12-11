// <copyright file="PickAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Picking;

/// <summary>
/// What a pick request could take from a warehouse.
/// </summary>
/// <param name="Stops">The stops that were taken, not yet in walking order.</param>
/// <param name="Shortages">What the warehouse could not cover: the item, the quantity requested and the quantity missing.</param>
public sealed record PickAllocation(IReadOnlyList<PickStop> Stops, IReadOnlyList<Dictionary<string, string>> Shortages);
