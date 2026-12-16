// <copyright file="DirectVsApportionedQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>Compares, per center, the direct cost with what the step-down cycles moved in and out.</summary>
/// <param name="Filter">The filters.</param>
public sealed record DirectVsApportionedQuery(ReportFilter Filter) : IQuery<DirectVsApportionedReportDto>;
