// <copyright file="ListQmcNcrsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Ncrs;

/// <summary>Lists the non-conformities, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListQmcNcrsQuery(GridRequest Grid, NcrFilters Filters) : IRequest<GridResult<QmcNcrDto>>;
