// <copyright file="DailySummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// The structured ERP daily summary of a user.
/// </summary>
/// <param name="GeneratedAt">When it was generated, in the time zone of the company.</param>
/// <param name="ReportDate">The day of the report ("yyyy-MM-dd").</param>
/// <param name="Timezone">The time zone of the company.</param>
/// <param name="Currency">The currency of the company.</param>
/// <param name="Locale">The language of the report.</param>
/// <param name="Tenant">The company.</param>
/// <param name="User">The recipient.</param>
/// <param name="EnabledModules">The sections of the report.</param>
/// <param name="Sections">The data of each section.</param>
public sealed record DailySummaryDto(
    DateTimeOffset GeneratedAt,
    string ReportDate,
    string Timezone,
    string Currency,
    string Locale,
    DailySummaryTenantDto Tenant,
    DailySummaryUserDto User,
    IReadOnlyList<string> EnabledModules,
    IReadOnlyDictionary<string, object?> Sections);
