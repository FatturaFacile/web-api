// <copyright file="GetTenureAnalyticsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>Measures the length of service of the people employed on a day.</summary>
/// <param name="Filter">The query string.</param>
public sealed record GetTenureAnalyticsQuery(HrAnalyticsFilter Filter) : IRequest<TenureAnalyticsDto>, IHrAnalyticsQuery;
