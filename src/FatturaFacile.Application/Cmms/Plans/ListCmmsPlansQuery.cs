// <copyright file="ListCmmsPlansQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Cmms.Plans;

/// <summary>Lists the maintenance plans.</summary>
/// <param name="Grid">The page, sort and column filters.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListCmmsPlansQuery(GridRequest Grid, CmmsPlanFilters Filters) : IRequest<GridResult<CmmsPlanDto>>;
