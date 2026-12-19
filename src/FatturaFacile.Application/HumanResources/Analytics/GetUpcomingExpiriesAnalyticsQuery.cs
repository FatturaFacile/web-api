// <copyright file="GetUpcomingExpiriesAnalyticsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>Lists the probation periods and the contracts that end in a window of days.</summary>
/// <param name="Filter">The query string.</param>
public sealed record GetUpcomingExpiriesAnalyticsQuery(HrAnalyticsFilter Filter) : IRequest<UpcomingExpiriesDto>, IHrAnalyticsQuery;
