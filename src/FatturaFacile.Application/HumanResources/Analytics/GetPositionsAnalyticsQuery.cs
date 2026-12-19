// <copyright file="GetPositionsAnalyticsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>Compares the budgeted headcount of the positions with the people employed.</summary>
/// <param name="Filter">The query string.</param>
public sealed record GetPositionsAnalyticsQuery(HrAnalyticsFilter Filter) : IRequest<PositionsAnalyticsDto>, IHrAnalyticsQuery;
