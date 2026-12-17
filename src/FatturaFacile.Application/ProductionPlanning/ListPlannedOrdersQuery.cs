// <copyright file="ListPlannedOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Lists planned orders by due date.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="MrpRunId">The run filter.</param>
/// <param name="OrderType">The type filter.</param>
/// <param name="Status">The status filter.</param>
public sealed record ListPlannedOrdersQuery(GridRequest Grid, string? MrpRunId, string? OrderType, string? Status) : IQuery<GridResult<MrpPlannedOrderDto>>;
