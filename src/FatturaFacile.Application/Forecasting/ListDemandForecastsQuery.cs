// <copyright file="ListDemandForecastsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Forecasting;

/// <summary>The latest forecast of every product and warehouse next to the current stock and thresholds.</summary>
/// <param name="ProductId">A product, or every one.</param>
/// <param name="WarehouseId">A warehouse, or every one.</param>
/// <param name="Search">A part of the product code or name.</param>
public sealed record ListDemandForecastsQuery(Guid? ProductId, Guid? WarehouseId, string? Search) : IQuery<IReadOnlyList<DemandRowDto>>;
