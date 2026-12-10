// <copyright file="DailySummaryRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Reports;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// What <see cref="DailySummaryAggregator"/> builds a summary for.
/// </summary>
/// <param name="Tenant">The company.</param>
/// <param name="Settings">The settings of the company.</param>
/// <param name="UserId">The recipient.</param>
/// <param name="UserName">The display name of the recipient.</param>
/// <param name="UserEmail">The address of the recipient.</param>
/// <param name="Locale">The language of the report.</param>
/// <param name="RequestedModules">The sections the recipient wants.</param>
public sealed record DailySummaryRequest(
    Tenant Tenant,
    TenantReportSetting Settings,
    Guid UserId,
    string UserName,
    string UserEmail,
    string Locale,
    IReadOnlyCollection<string> RequestedModules);
