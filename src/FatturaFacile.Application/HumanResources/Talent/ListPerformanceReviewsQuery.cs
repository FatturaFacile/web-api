// <copyright file="ListPerformanceReviewsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Lists the performance reviews, latest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListPerformanceReviewsQuery(GridRequest Grid) : IRequest<GridResult<PerformanceReviewDto>>;
