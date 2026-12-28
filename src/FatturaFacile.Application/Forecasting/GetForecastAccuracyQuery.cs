// <copyright file="GetForecastAccuracyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Forecasting;

/// <summary>MAPE and WAPE of the forecasts of closed periods against the quantities sold.</summary>
/// <param name="ProductId">A product, or every one.</param>
/// <param name="WarehouseId">A warehouse, or every one.</param>
/// <param name="Search">A part of the product code or name.</param>
public sealed record GetForecastAccuracyQuery(Guid? ProductId, Guid? WarehouseId, string? Search) : IQuery<AccuracyDto>;
