// <copyright file="GenerateDemandForecastCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Forecasts the demand of the products and warehouses with sales.</summary>
/// <param name="ProductId">A product, or every one.</param>
/// <param name="WarehouseId">A warehouse, or every one.</param>
/// <param name="PeriodsAhead">The months to forecast, 1 when absent.</param>
/// <param name="ServiceLevel">The service level of the safety stock, 95% when absent.</param>
public sealed record GenerateDemandForecastCommand(Guid? ProductId, Guid? WarehouseId, int? PeriodsAhead, decimal? ServiceLevel)
    : ICommand<IReadOnlyList<SkuDemandForecastDto>>, ITransactionalRequest;
