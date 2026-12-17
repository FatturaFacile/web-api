// <copyright file="ListProductionOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Lists the production orders.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status.</param>
/// <param name="MfgItemId">The produced item.</param>
/// <param name="Search">A part of the order number, item code or item name.</param>
public sealed record ListProductionOrdersQuery(GridRequest Grid, string? Status, string? MfgItemId, string? Search) : IQuery<GridResult<ProductionOrderDto>>;
