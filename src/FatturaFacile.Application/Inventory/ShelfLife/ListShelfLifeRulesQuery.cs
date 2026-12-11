// <copyright file="ListShelfLifeRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Lists the shelf-life rules, the highest priority first, with the grid protocol (the legacy "CustomerShelfLifeRuleController::index").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="CustomerId">The customer to keep.</param>
/// <param name="CustomerFilterRequested">Whether a customer filter was sent.</param>
/// <param name="SalesChannel">The sales channel to keep.</param>
/// <param name="StockItemId">The item to keep.</param>
/// <param name="ItemFilterRequested">Whether an item filter was sent.</param>
/// <param name="IsActive">Keeps the active (true) or inactive (false) rules; null keeps all.</param>
public sealed record ListShelfLifeRulesQuery(
    GridRequest Grid,
    Guid? CustomerId,
    bool CustomerFilterRequested,
    string? SalesChannel,
    Guid? StockItemId,
    bool ItemFilterRequested,
    bool? IsActive) : IQuery<GridResult<CustomerShelfLifeRuleDto>>;
