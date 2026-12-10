// <copyright file="ListCycleCountPlansQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Lists the cycle count plans by name, optionally of one warehouse.
/// </summary>
/// <param name="WarehouseId">The warehouse to filter by.</param>
/// <param name="WarehouseFilterRequested">Whether a warehouse filter was sent.</param>
public sealed record ListCycleCountPlansQuery(Guid? WarehouseId, bool WarehouseFilterRequested) : IQuery<IReadOnlyList<CycleCountPlanDto>>;
