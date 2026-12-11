// <copyright file="DeleteShelfLifeRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Deletes a shelf-life rule (the legacy "CustomerShelfLifeRuleController::destroy").
/// </summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteShelfLifeRuleCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
