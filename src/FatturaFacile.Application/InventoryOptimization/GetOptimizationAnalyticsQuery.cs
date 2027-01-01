// <copyright file="GetOptimizationAnalyticsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The get optimization analytics query.</summary>
/// <param name="WarehouseId">The warehouse id.</param>
public sealed record GetOptimizationAnalyticsQuery(Guid? WarehouseId) : IRequest<AnalyticsDto>;
