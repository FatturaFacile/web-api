// <copyright file="GetShelfLifeDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Gets the shelf-life dashboard: the indicators per traffic-light class and the matrix of lots in bins, soonest to expire first (the
/// legacy "ShelfLifeController::dashboard").
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record GetShelfLifeDashboardQuery(GridRequest Grid, ShelfLifeFilter Filter) : IQuery<ShelfLifeDashboardResult>;
