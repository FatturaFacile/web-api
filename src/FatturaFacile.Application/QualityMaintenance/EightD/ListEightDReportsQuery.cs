// <copyright file="ListEightDReportsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Lists the 8D reports, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListEightDReportsQuery(GridRequest Grid, EightDFilters Filters) : IRequest<GridResult<EightDDto>>;
