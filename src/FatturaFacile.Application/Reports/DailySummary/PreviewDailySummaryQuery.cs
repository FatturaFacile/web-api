// <copyright file="PreviewDailySummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// Renders the live ERP daily summary of the signed-in user; a value that is not sent falls back to the stored preference of
/// the user (every section and the language of the company when there is none).
/// </summary>
public sealed record PreviewDailySummaryQuery : IQuery<DailySummaryPreviewDto>
{
    /// <summary>Gets the language, or null.</summary>
    public string? Language { get; init; }

    /// <summary>Gets whether the dashboard section is included, or null.</summary>
    public bool? IncludeDashboard { get; init; }

    /// <summary>Gets whether the billing section is included, or null.</summary>
    public bool? IncludeBilling { get; init; }

    /// <summary>Gets whether the deadlines section is included, or null.</summary>
    public bool? IncludeDeadlines { get; init; }

    /// <summary>Gets whether the CRM section is included, or null.</summary>
    public bool? IncludeCrm { get; init; }

    /// <summary>Gets whether the calendar section is included, or null.</summary>
    public bool? IncludeCalendar { get; init; }

    /// <summary>Gets whether the inventory section is included, or null.</summary>
    public bool? IncludeInventory { get; init; }

    /// <summary>Gets whether the support section is included, or null.</summary>
    public bool? IncludeSupport { get; init; }

    /// <summary>Gets whether the news section is included, or null.</summary>
    public bool? IncludeNews { get; init; }

    /// <summary>Gets whether the insights section is included, or null.</summary>
    public bool? IncludeInsights { get; init; }
}
