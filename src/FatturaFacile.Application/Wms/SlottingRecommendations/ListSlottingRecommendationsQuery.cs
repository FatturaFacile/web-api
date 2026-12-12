// <copyright file="ListSlottingRecommendationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// Lists the slotting recommendations, newest first, filtered by warehouse, status, class and stock item (Laravel
/// "SlottingRecommendationController::index").
/// </summary>
/// <param name="Grid">The paging, sorting and column filters.</param>
/// <param name="WarehouseId">The warehouse, as sent.</param>
/// <param name="Status">The status.</param>
/// <param name="AbcClass">The velocity class.</param>
/// <param name="StockItemId">The stock item, as sent.</param>
public sealed record ListSlottingRecommendationsQuery(GridRequest Grid, string? WarehouseId, string? Status, string? AbcClass, string? StockItemId)
    : IQuery<GridResult<SlottingRecommendationDto>>;
