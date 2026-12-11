// <copyright file="DeletePutawayRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Putaway;

/// <summary>
/// Deletes a putaway rule (the legacy "PutawayController::destroy", a manager decision).
/// </summary>
/// <param name="Id">The rule.</param>
public sealed record DeletePutawayRuleCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
