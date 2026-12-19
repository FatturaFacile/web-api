// <copyright file="GetTurnoverAnalyticsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>Measures the turnover of a range, by period.</summary>
/// <param name="Filter">The query string.</param>
public sealed record GetTurnoverAnalyticsQuery(HrAnalyticsFilter Filter) : IRequest<TurnoverAnalyticsDto>, IHrAnalyticsQuery;
