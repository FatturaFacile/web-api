// <copyright file="RunReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>One page of a report that is not saved.</summary>
/// <param name="Document">The definition.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The rows of a page.</param>
public sealed record RunReportQuery(ReportDocument Document, int? Page, int? PerPage) : IQuery<ReportResultDto>;
