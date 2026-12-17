// <copyright file="ListCapaActionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Quality.Nonconformities;
using MediatR;

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>Lists the corrective and preventive actions.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListCapaActionsQuery(GridRequest Grid, CapaFilters Filters) : IRequest<GridResult<CapaActionDto>>;
