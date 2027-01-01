// <copyright file="ListSeasonalIndicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list seasonal indices query.</summary>
/// <param name="StockItemId">The stock item id.</param>
/// <param name="WarehouseId">The warehouse id.</param>
public sealed record ListSeasonalIndicesQuery(Guid? StockItemId, Guid? WarehouseId) : IRequest<IReadOnlyList<SeasonalIndexDto>>;
