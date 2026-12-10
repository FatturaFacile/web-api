// <copyright file="ReportPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Reports.Preferences;
using FatturaFacile.Application.Reports.TenantSettings;
using FatturaFacile.Domain.Reports;

namespace FatturaFacile.Application.Reports.Common;

/// <summary>
/// Builds the views of the report preferences and settings.
/// </summary>
public static class ReportPresenter
{
    /// <summary>Builds the view of the preferences of a user.</summary>
    /// <param name="preference">The preferences.</param>
    /// <param name="saved">Whether they are stored; unsaved defaults have no identifier.</param>
    /// <returns>The view.</returns>
    public static NotificationPreferenceDto Present(NotificationPreference preference, bool saved)
    {
        ArgumentNullException.ThrowIfNull(preference);
        return new NotificationPreferenceDto
        {
            Id = saved ? preference.Id : null,
            TenantId = preference.TenantId,
            UserId = preference.UserId,
            Enabled = preference.Enabled,
            Frequency = preference.Frequency,
            CustomCron = preference.CustomCron,
            SendTime = preference.SendTime,
            DayOfWeek = preference.DayOfWeek,
            DayOfMonth = preference.DayOfMonth,
            Language = preference.Language,
            IncludeDashboard = preference.IncludeDashboard,
            IncludeBilling = preference.IncludeBilling,
            IncludeDeadlines = preference.IncludeDeadlines,
            IncludeCrm = preference.IncludeCrm,
            IncludeCalendar = preference.IncludeCalendar,
            IncludeInventory = preference.IncludeInventory,
            IncludeSupport = preference.IncludeSupport,
            IncludeNews = preference.IncludeNews,
            IncludeInsights = preference.IncludeInsights,
            LastSentAt = preference.LastSentAt,
            LastPeriodKey = preference.LastPeriodKey,
            UnsubscribedAt = preference.UnsubscribedAt,
            CreatedAt = saved ? preference.CreatedAt : null,
            UpdatedAt = saved ? preference.UpdatedAt : null,
        };
    }

    /// <summary>Builds the view of the settings of a company.</summary>
    /// <param name="settings">The settings.</param>
    /// <param name="saved">Whether they are stored; unsaved defaults have no identifier.</param>
    /// <returns>The view.</returns>
    public static TenantReportSettingDto Present(TenantReportSetting settings, bool saved)
    {
        ArgumentNullException.ThrowIfNull(settings);
        return new TenantReportSettingDto
        {
            Id = saved ? settings.Id : null,
            TenantId = settings.TenantId,
            Timezone = settings.Timezone,
            DefaultFrequency = settings.DefaultFrequency,
            DefaultSendTime = settings.DefaultSendTime,
            SenderName = settings.SenderName,
            SenderEmail = settings.SenderEmail,
            LogoUrl = settings.LogoUrl,
            PrimaryColor = settings.PrimaryColor,
            SecondaryColor = settings.SecondaryColor,
            CustomHeaderHtml = settings.CustomHeaderHtml,
            CustomFooterHtml = settings.CustomFooterHtml,
            EnabledModules = settings.EffectiveEnabledModules(),
            RateLimitPerHour = settings.RateLimitPerHour,
            UpdatedAt = saved ? settings.UpdatedAt : null,
        };
    }
}
