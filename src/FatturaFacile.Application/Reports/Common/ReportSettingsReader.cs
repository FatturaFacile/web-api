// <copyright file="ReportSettingsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Reports.Common;

/// <summary>
/// Reads the report settings of a company and the report preferences of a user, falling back to the defaults (Laravel
/// "firstOrNew"): the fallback is a new object that is not tracked, so it is never saved by accident.
/// </summary>
/// <param name="settings">The company settings.</param>
/// <param name="preferences">The user preferences.</param>
/// <param name="tenants">The companies.</param>
public sealed class ReportSettingsReader(
    IRepository<TenantReportSetting> settings,
    IRepository<NotificationPreference> preferences,
    IRepository<Tenant> tenants)
{
    /// <summary>Finds a company.</summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The company, or null.</returns>
    public Task<Tenant?> FindTenantAsync(Guid tenantId, CancellationToken cancellationToken) =>
        tenants.GetByIdAsync(tenantId, cancellationToken);

    /// <summary>Reads the settings of a company.</summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="tenant">The company record, or null when it is unknown.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored settings, or the defaults.</returns>
    public Task<Stored<TenantReportSetting>> SettingsAsync(Guid tenantId, Tenant? tenant, CancellationToken cancellationToken) =>
        SettingsCoreAsync(tenantId, tenant, cancellationToken);

    /// <summary>Reads the preferences of a user.</summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="userId">The user.</param>
    /// <param name="defaults">The company settings the unsaved defaults follow.</param>
    /// <param name="tenant">The company record, or null when it is unknown.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored preferences, or the defaults.</returns>
    public Task<Stored<NotificationPreference>> PreferenceAsync(Guid tenantId, Guid userId, TenantReportSetting defaults, Tenant? tenant, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(defaults);
        return PreferenceCoreAsync(tenantId, userId, defaults, tenant, cancellationToken);
    }

    private async Task<Stored<TenantReportSetting>> SettingsCoreAsync(Guid tenantId, Tenant? tenant, CancellationToken cancellationToken)
    {
        var found = (await settings.ListAsync(s => s.TenantId == tenantId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (found is not null)
        {
            return new Stored<TenantReportSetting>(found, Saved: true);
        }

        var fresh = new TenantReportSetting();
        fresh.AssignTenant(tenantId);
        fresh.Apply(new TenantReportSettingValues { Timezone = ReportLanguages.DefaultTimeZoneFor(tenant?.Country) });
        return new Stored<TenantReportSetting>(fresh, Saved: false);
    }

    private async Task<Stored<NotificationPreference>> PreferenceCoreAsync(Guid tenantId, Guid userId, TenantReportSetting defaults, Tenant? tenant, CancellationToken cancellationToken)
    {
        var found = (await preferences.ListAsync(p => p.TenantId == tenantId && p.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (found is not null)
        {
            return new Stored<NotificationPreference>(found, Saved: true);
        }

        var fresh = new NotificationPreference(userId);
        fresh.AssignTenant(tenantId);
        fresh.Apply(new NotificationPreferenceSettings
        {
            Frequency = defaults.DefaultFrequency,
            SendTime = defaults.DefaultSendTime,
            Language = ReportLanguages.DefaultFor(tenant?.Country),
        });
        return new Stored<NotificationPreference>(fresh, Saved: false);
    }
}
