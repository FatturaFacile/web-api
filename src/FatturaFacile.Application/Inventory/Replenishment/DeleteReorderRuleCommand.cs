// <copyright file="DeleteReorderRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Replenishment;

/// <summary>
/// Deletes a reorder rule (the legacy "ReplenishmentController::destroy").
/// </summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteReorderRuleCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
