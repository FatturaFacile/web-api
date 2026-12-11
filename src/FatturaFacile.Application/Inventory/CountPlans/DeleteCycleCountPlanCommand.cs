// <copyright file="DeleteCycleCountPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Deletes a cycle count plan (owner or admin). The sessions it already opened are kept.
/// </summary>
/// <param name="Id">The plan.</param>
public sealed record DeleteCycleCountPlanCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
