// <copyright file="ListQmcWorkOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.WorkOrders;

/// <summary>Lists the work orders.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListQmcWorkOrdersQuery(GridRequest Grid, QmcWorkOrderFilters Filters) : IRequest<GridResult<QmcWorkOrderDto>>;
