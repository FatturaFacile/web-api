// <copyright file="ListAssignedInventoryCountsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Lists the counts being counted (at most 200, by scheduled day), for the counters: the ones assigned to the current user, or all of
/// them.
/// </summary>
/// <param name="OnlyMine">Whether to list only the counts assigned to the current user ("assigned_to=me").</param>
public sealed record ListAssignedInventoryCountsQuery(bool OnlyMine) : IQuery<IReadOnlyList<InventoryCountSessionDto>>;
