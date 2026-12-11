// <copyright file="ListPutawayRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Lists the putaway rules in the order they are tried.
/// </summary>
/// <param name="WarehouseId">The warehouse to list the rules of.</param>
/// <param name="WarehouseFilterRequested">Whether a warehouse filter was sent.</param>
public sealed record ListPutawayRulesQuery(Guid? WarehouseId, bool WarehouseFilterRequested) : IQuery<IReadOnlyList<PutawayRuleDto>>;
