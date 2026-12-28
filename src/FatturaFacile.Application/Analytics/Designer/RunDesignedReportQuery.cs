// <copyright file="RunDesignedReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>One page of a saved report.</summary>
/// <param name="Id">The report.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The rows of a page.</param>
public sealed record RunDesignedReportQuery(Guid Id, int? Page, int? PerPage) : IQuery<ReportResultDto>;
