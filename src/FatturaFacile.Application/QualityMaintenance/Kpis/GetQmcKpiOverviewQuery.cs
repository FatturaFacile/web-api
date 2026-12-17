// <copyright file="GetQmcKpiOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Kpis;

/// <summary>Reads both indicator sets with the alerts.</summary>
/// <param name="From">The first day, by default 90 days before the last.</param>
/// <param name="To">The last day, by default today.</param>
public sealed record GetQmcKpiOverviewQuery(string? From, string? To) : IRequest<QmcKpiOverviewDto>, IKpiPeriodRequest;
