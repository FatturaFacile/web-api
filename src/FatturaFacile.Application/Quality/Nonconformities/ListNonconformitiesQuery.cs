// <copyright file="ListNonconformitiesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Lists the non-conformities.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filters">The filters of the list.</param>
public sealed record ListNonconformitiesQuery(GridRequest Grid, NonconformityFilters Filters) : IRequest<GridResult<NonconformityDto>>;
