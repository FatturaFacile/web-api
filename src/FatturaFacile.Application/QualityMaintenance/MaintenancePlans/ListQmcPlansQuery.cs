// <copyright file="ListQmcPlansQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Lists the maintenance plans of the plants.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListQmcPlansQuery(GridRequest Grid, QmcPlanFilters Filters) : IRequest<GridResult<QmcMaintenancePlanDto>>;
