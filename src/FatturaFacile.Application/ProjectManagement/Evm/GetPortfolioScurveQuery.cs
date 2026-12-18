// <copyright file="GetPortfolioScurveQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>Reads the cumulative planned value, earned value and actual cost of projects by period, with the forecast of the estimate at completion.</summary>
/// <param name="ProjectIds">The projects; all of them when none.</param>
/// <param name="Granularity">The period: day, week or month (default).</param>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record GetPortfolioScurveQuery(IReadOnlyList<string> ProjectIds, string? Granularity, string? From, string? To) : IQuery<IReadOnlyDictionary<string, object?>>;
