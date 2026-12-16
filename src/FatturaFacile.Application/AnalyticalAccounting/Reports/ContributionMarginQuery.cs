// <copyright file="ContributionMarginQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>Builds the contribution margin income statement of the management ledger, with an optional breakdown by dimension.</summary>
/// <param name="Filter">The filters.</param>
public sealed record ContributionMarginQuery(ReportFilter Filter) : IQuery<ContributionMarginReportDto>;
