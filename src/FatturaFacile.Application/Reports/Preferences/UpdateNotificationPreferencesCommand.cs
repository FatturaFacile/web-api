// <copyright file="UpdateNotificationPreferencesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Reports.Preferences;

/// <summary>
/// Creates or replaces the scheduled ERP report preferences of the signed-in user. Every field but the optional ones is required
/// (Laravel "UpdateScheduledNotificationPreferenceRequest").
/// </summary>
public sealed record UpdateNotificationPreferencesCommand : ICommand<NotificationPreferenceDto>, ITransactionalRequest
{
    /// <summary>Gets a value indicating whether the report is sent.</summary>
    public bool? Enabled { get; init; }

    /// <summary>Gets the frequency.</summary>
    public string? Frequency { get; init; }

    /// <summary>Gets the cron expression, required for the "custom_cron" frequency.</summary>
    public string? CustomCron { get; init; }

    /// <summary>Gets the time of day ("HH:mm").</summary>
    public string? SendTime { get; init; }

    /// <summary>Gets the day of the week (0 to 6).</summary>
    public int? DayOfWeek { get; init; }

    /// <summary>Gets the day of the month (1 to 31).</summary>
    public int? DayOfMonth { get; init; }

    /// <summary>Gets the language.</summary>
    public string? Language { get; init; }

    /// <summary>Gets a value indicating whether the dashboard section is included.</summary>
    public bool? IncludeDashboard { get; init; }

    /// <summary>Gets a value indicating whether the billing section is included.</summary>
    public bool? IncludeBilling { get; init; }

    /// <summary>Gets a value indicating whether the deadlines section is included.</summary>
    public bool? IncludeDeadlines { get; init; }

    /// <summary>Gets a value indicating whether the CRM section is included.</summary>
    public bool? IncludeCrm { get; init; }

    /// <summary>Gets a value indicating whether the calendar section is included.</summary>
    public bool? IncludeCalendar { get; init; }

    /// <summary>Gets a value indicating whether the inventory section is included.</summary>
    public bool? IncludeInventory { get; init; }

    /// <summary>Gets a value indicating whether the support section is included.</summary>
    public bool? IncludeSupport { get; init; }

    /// <summary>Gets a value indicating whether the news section is included.</summary>
    public bool? IncludeNews { get; init; }

    /// <summary>Gets a value indicating whether the insights section is included.</summary>
    public bool? IncludeInsights { get; init; }
}
