// <copyright file="GetDssBridgeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>Reads the variance bridge.</summary>
/// <param name="Filter">The global filter.</param>
public sealed record GetDssBridgeQuery(DssFilterInput Filter) : IQuery<DssBridgeDto>;
