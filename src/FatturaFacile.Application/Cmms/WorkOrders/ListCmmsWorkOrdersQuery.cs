// <copyright file="ListCmmsWorkOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Lists the work orders.</summary>
/// <param name="Grid">The page, sort and column filters.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListCmmsWorkOrdersQuery(GridRequest Grid, CmmsWorkOrderFilters Filters) : IRequest<GridResult<CmmsWorkOrderSheetDto>>;
