// <copyright file="CmmsReportScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>The raw query parameters of a report.</summary>
/// <param name="From">The first day; 90 days before the end when absent.</param>
/// <param name="To">The last day; now when absent.</param>
/// <param name="AssetId">The asset whose subtree is reported.</param>
public sealed record CmmsReportScope(string? From = null, string? To = null, string? AssetId = null);
