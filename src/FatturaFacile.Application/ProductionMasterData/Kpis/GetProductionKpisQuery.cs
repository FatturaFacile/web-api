// <copyright file="GetProductionKpisQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Kpis;

/// <summary>Reads the production KPIs.</summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="WorkCenterId">The work center, or null for all.</param>
public sealed record GetProductionKpisQuery(string? From, string? To, string? WorkCenterId) : IQuery<ProductionKpiDto>;
