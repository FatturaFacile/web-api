// <copyright file="GetReportDefinitionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics;

/// <summary>One saved report.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetReportDefinitionQuery(Guid Id) : IQuery<ReportDefinitionDto>;
