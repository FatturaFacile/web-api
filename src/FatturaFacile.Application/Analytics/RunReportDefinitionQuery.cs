// <copyright file="RunReportDefinitionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics;

/// <summary>Calculates a saved report as of today.</summary>
/// <param name="Id">The identifier.</param>
public sealed record RunReportDefinitionQuery(Guid Id) : IQuery<KpiReportDto>;
