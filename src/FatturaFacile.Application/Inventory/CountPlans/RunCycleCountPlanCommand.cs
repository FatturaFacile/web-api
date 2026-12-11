// <copyright file="RunCycleCountPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Counts;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Runs a cycle count plan now: opens a count session for the items in its scope and schedules the next run.
/// </summary>
/// <param name="Id">The plan.</param>
public sealed record RunCycleCountPlanCommand(Guid Id) : ICommand<InventoryCountSessionDto>, ITransactionalRequest;
