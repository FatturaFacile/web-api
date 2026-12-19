// <copyright file="GetHeadcountAnalyticsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>Counts the people employed on a day, with the headcount at the end of each month of the range.</summary>
/// <param name="Filter">The query string.</param>
public sealed record GetHeadcountAnalyticsQuery(HrAnalyticsFilter Filter) : IRequest<HeadcountAnalyticsDto>, IHrAnalyticsQuery;
