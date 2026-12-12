// <copyright file="ShelfLifeDashboardResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// The answer of the shelf-life dashboard: the matrix of lots in bins (a page, or the values of a column) and the indicators.
/// </summary>
/// <param name="Rows">The grid answer.</param>
/// <param name="Kpis">The indicators.</param>
public sealed record ShelfLifeDashboardResult(GridResult<ShelfLifeDashboardRowDto> Rows, ShelfLifeKpisDto Kpis);
