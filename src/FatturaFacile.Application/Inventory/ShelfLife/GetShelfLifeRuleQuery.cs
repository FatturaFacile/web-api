// <copyright file="GetShelfLifeRuleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Reads a shelf-life rule (the legacy "CustomerShelfLifeRuleController::show").
/// </summary>
/// <param name="Id">The rule.</param>
public sealed record GetShelfLifeRuleQuery(Guid Id) : IQuery<CustomerShelfLifeRuleDto>;
