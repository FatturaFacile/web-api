// <copyright file="GetDssOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Reads the executive overview.</summary>
/// <param name="Filter">The global filter.</param>
public sealed record GetDssOverviewQuery(DssFilterInput Filter) : IQuery<DssOverviewDto>;
