// <copyright file="GetProductionCostReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>The cost report of an order.</summary>
/// <param name="Id">The order.</param>
public sealed record GetProductionCostReportQuery(Guid Id) : IQuery<ProductionCostReportDto>;
