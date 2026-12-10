// <copyright file="NotificationPreference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Reports;

/// <summary>
/// The scheduled ERP report preferences of one user in one company (table "notification_preferences").
/// </summary>
/// <param name="userId">The user.</param>
public sealed class NotificationPreference(Guid userId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest cron expression.</summary>
    public const int CustomCronMaxLength = 120;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the user.</summary>
    public Guid UserId { get; } = userId;

    /// <summary>Gets a value indicating whether the report is sent.</summary>
    public bool Enabled { get; private set; } = true;

    /// <summary>Gets the frequency.</summary>
    public string Frequency { get; private set; } = ReportFrequencies.Daily;

    /// <summary>Gets the cron expression of the "custom_cron" frequency.</summary>
    public string? CustomCron { get; private set; }

    /// <summary>Gets the time of day ("HH:mm").</summary>
    public string SendTime { get; private set; } = "07:00";

    /// <summary>Gets the day of the week of the weekly frequency.</summary>
    public int? DayOfWeek { get; private set; }

    /// <summary>Gets the day of the month of the monthly frequency.</summary>
    public int? DayOfMonth { get; private set; }

    /// <summary>Gets the language of the report.</summary>
    public string Language { get; private set; } = ReportLanguages.ItalianSwiss;

    /// <summary>Gets a value indicating whether the dashboard section is included.</summary>
    public bool IncludeDashboard { get; private set; } = true;

    /// <summary>Gets a value indicating whether the billing section is included.</summary>
    public bool IncludeBilling { get; private set; } = true;

    /// <summary>Gets a value indicating whether the deadlines section is included.</summary>
    public bool IncludeDeadlines { get; private set; } = true;

    /// <summary>Gets a value indicating whether the CRM section is included.</summary>
    public bool IncludeCrm { get; private set; } = true;

    /// <summary>Gets a value indicating whether the calendar section is included.</summary>
    public bool IncludeCalendar { get; private set; } = true;

    /// <summary>Gets a value indicating whether the inventory section is included.</summary>
    public bool IncludeInventory { get; private set; } = true;

    /// <summary>Gets a value indicating whether the support section is included.</summary>
    public bool IncludeSupport { get; private set; } = true;

    /// <summary>Gets a value indicating whether the news section is included.</summary>
    public bool IncludeNews { get; private set; } = true;

    /// <summary>Gets a value indicating whether the insights section is included.</summary>
    public bool IncludeInsights { get; private set; } = true;

    /// <summary>Gets the last time a report was sent.</summary>
    public DateTime? LastSentAt { get; }

    /// <summary>Gets the period key of the last report.</summary>
    public string? LastPeriodKey { get; }

    /// <summary>Gets when the user unsubscribed.</summary>
    public DateTime? UnsubscribedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Gets the sections the user wants, in the order of the report.</summary>
    /// <returns>The section keys.</returns>
    public IReadOnlyList<string> SelectedModules()
    {
        var flags = new[] { IncludeDashboard, IncludeBilling, IncludeDeadlines, IncludeCrm, IncludeCalendar, IncludeInventory, IncludeSupport, IncludeNews, IncludeInsights };
        return [.. ReportModules.All.Where((_, index) => flags[index])];
    }

    /// <summary>Replaces the choices; an enabled report clears a previous unsubscription.</summary>
    /// <param name="settings">The choices.</param>
    public void Apply(NotificationPreferenceSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        Enabled = settings.Enabled;
        Frequency = CatalogText.Required(settings.Frequency, 20, nameof(settings));
        CustomCron = CatalogText.Optional(settings.CustomCron, CustomCronMaxLength, nameof(settings));
        SendTime = CatalogText.Required(settings.SendTime, 5, nameof(settings));
        DayOfWeek = settings.DayOfWeek;
        DayOfMonth = settings.DayOfMonth;
        Language = CatalogText.Required(settings.Language, 10, nameof(settings));
        IncludeDashboard = settings.IncludeDashboard;
        IncludeBilling = settings.IncludeBilling;
        IncludeDeadlines = settings.IncludeDeadlines;
        IncludeCrm = settings.IncludeCrm;
        IncludeCalendar = settings.IncludeCalendar;
        IncludeInventory = settings.IncludeInventory;
        IncludeSupport = settings.IncludeSupport;
        IncludeNews = settings.IncludeNews;
        IncludeInsights = settings.IncludeInsights;
        if (settings.Enabled)
        {
            UnsubscribedAt = null;
        }
    }

    /// <summary>Switches the report off after the recipient unsubscribed.</summary>
    /// <param name="at">The UTC instant.</param>
    public void Unsubscribe(DateTime at)
    {
        Enabled = false;
        UnsubscribedAt = at;
    }
}
