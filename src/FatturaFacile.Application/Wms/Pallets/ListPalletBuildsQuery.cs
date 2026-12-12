// <copyright file="ListPalletBuildsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Lists pallet builds.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="WarehouseId">The warehouse filter.</param>
/// <param name="Status">The state filter.</param>
/// <param name="Search">The destination or carrier filter.</param>
public sealed record ListPalletBuildsQuery(GridRequest Grid, string? WarehouseId, string? Status, string? Search) : IQuery<GridResult<PalletBuildDto>>;
