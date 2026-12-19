// <copyright file="GetAbsenteeismAnalyticsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>Measures the absenteeism of a range from the approved leave requests.</summary>
/// <param name="Filter">The query string.</param>
public sealed record GetAbsenteeismAnalyticsQuery(HrAnalyticsFilter Filter) : IRequest<AbsenteeismAnalyticsDto>, IHrAnalyticsQuery;
