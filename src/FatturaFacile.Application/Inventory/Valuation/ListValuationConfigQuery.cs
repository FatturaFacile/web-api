// <copyright file="ListValuationConfigQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Lists the effective valuation method of the items (the legacy "InventoryValuationConfigController::index"), ordered by SKU.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="ItemId">The item to keep.</param>
/// <param name="CategoryId">The category to keep.</param>
public sealed record ListValuationConfigQuery(GridRequest Grid, Guid? ItemId, Guid? CategoryId) : IQuery<GridResult<ValuationConfigRowDto>>;
