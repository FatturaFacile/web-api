// <copyright file="NotificationPreferenceSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Reports;

/// <summary>
/// The values a user chooses for the scheduled ERP report.
/// </summary>
public sealed record NotificationPreferenceSettings
{
    /// <summary>Gets a value indicating whether the report is sent.</summary>
    public bool Enabled { get; init; } = true;

    /// <summary>Gets the frequency, see <see cref="ReportFrequencies"/>.</summary>
    public string Frequency { get; init; } = ReportFrequencies.Daily;

    /// <summary>Gets the cron expression of the "custom_cron" frequency.</summary>
    public string? CustomCron { get; init; }

    /// <summary>Gets the time of day ("HH:mm").</summary>
    public string SendTime { get; init; } = "07:00";

    /// <summary>Gets the day of the week (0 to 6) of the weekly frequency.</summary>
    public int? DayOfWeek { get; init; }

    /// <summary>Gets the day of the month (1 to 31) of the monthly frequency.</summary>
    public int? DayOfMonth { get; init; }

    /// <summary>Gets the language of the report.</summary>
    public string Language { get; init; } = ReportLanguages.ItalianSwiss;

    /// <summary>Gets a value indicating whether the dashboard section is included.</summary>
    public bool IncludeDashboard { get; init; } = true;

    /// <summary>Gets a value indicating whether the billing section is included.</summary>
    public bool IncludeBilling { get; init; } = true;

    /// <summary>Gets a value indicating whether the deadlines section is included.</summary>
    public bool IncludeDeadlines { get; init; } = true;

    /// <summary>Gets a value indicating whether the CRM section is included.</summary>
    public bool IncludeCrm { get; init; } = true;

    /// <summary>Gets a value indicating whether the calendar section is included.</summary>
    public bool IncludeCalendar { get; init; } = true;

    /// <summary>Gets a value indicating whether the inventory section is included.</summary>
    public bool IncludeInventory { get; init; } = true;

    /// <summary>Gets a value indicating whether the support section is included.</summary>
    public bool IncludeSupport { get; init; } = true;

    /// <summary>Gets a value indicating whether the news section is included.</summary>
    public bool IncludeNews { get; init; } = true;

    /// <summary>Gets a value indicating whether the insights section is included.</summary>
    public bool IncludeInsights { get; init; } = true;
}
