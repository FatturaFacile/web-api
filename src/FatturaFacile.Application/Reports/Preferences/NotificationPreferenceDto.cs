// <copyright file="NotificationPreferenceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.Preferences;

/// <summary>
/// The scheduled ERP report preferences of a user as the API returns them; a user who never saved any gets the defaults with a
/// null identifier.
/// </summary>
public sealed record NotificationPreferenceDto
{
    /// <summary>Gets the preference, or null for the unsaved defaults.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the user.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets a value indicating whether the report is sent.</summary>
    public bool Enabled { get; init; }

    /// <summary>Gets the frequency.</summary>
    public string Frequency { get; init; } = string.Empty;

    /// <summary>Gets the cron expression.</summary>
    public string? CustomCron { get; init; }

    /// <summary>Gets the time of day.</summary>
    public string SendTime { get; init; } = string.Empty;

    /// <summary>Gets the day of the week.</summary>
    public int? DayOfWeek { get; init; }

    /// <summary>Gets the day of the month.</summary>
    public int? DayOfMonth { get; init; }

    /// <summary>Gets the language.</summary>
    public string Language { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the dashboard section is included.</summary>
    public bool IncludeDashboard { get; init; }

    /// <summary>Gets a value indicating whether the billing section is included.</summary>
    public bool IncludeBilling { get; init; }

    /// <summary>Gets a value indicating whether the deadlines section is included.</summary>
    public bool IncludeDeadlines { get; init; }

    /// <summary>Gets a value indicating whether the CRM section is included.</summary>
    public bool IncludeCrm { get; init; }

    /// <summary>Gets a value indicating whether the calendar section is included.</summary>
    public bool IncludeCalendar { get; init; }

    /// <summary>Gets a value indicating whether the inventory section is included.</summary>
    public bool IncludeInventory { get; init; }

    /// <summary>Gets a value indicating whether the support section is included.</summary>
    public bool IncludeSupport { get; init; }

    /// <summary>Gets a value indicating whether the news section is included.</summary>
    public bool IncludeNews { get; init; }

    /// <summary>Gets a value indicating whether the insights section is included.</summary>
    public bool IncludeInsights { get; init; }

    /// <summary>Gets when the last report was sent.</summary>
    public DateTime? LastSentAt { get; init; }

    /// <summary>Gets the period key of the last report.</summary>
    public string? LastPeriodKey { get; init; }

    /// <summary>Gets when the user unsubscribed.</summary>
    public DateTime? UnsubscribedAt { get; init; }

    /// <summary>Gets when the preference was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when the preference was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
