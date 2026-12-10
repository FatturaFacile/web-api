// <copyright file="ReportTrackingScope.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Reports.Tracking;

/// <summary>
/// Opens the records the public tracking and unsubscribe links point to. These routes know only the identifier of the record, so
/// only that record is read across companies and the request then switches to the company that owns it: everything after that
/// runs inside that company.
/// </summary>
/// <param name="crossDeliveries">The cross-company delivery reader.</param>
/// <param name="crossPreferences">The cross-company preference reader.</param>
/// <param name="deliveries">The deliveries of the active company.</param>
/// <param name="preferences">The preferences of the active company.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class ReportTrackingScope(
    ICrossTenantReader<ScheduledReportDelivery> crossDeliveries,
    ICrossTenantReader<NotificationPreference> crossPreferences,
    IRepository<ScheduledReportDelivery> deliveries,
    IRepository<NotificationPreference> preferences,
    ITenantProvider tenants)
{
    /// <summary>Opens a delivery.</summary>
    /// <param name="id">The delivery.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked delivery (the request now runs in its company), or null when it does not exist.</returns>
    public Task<ScheduledReportDelivery?> OpenDeliveryAsync(Guid id, CancellationToken cancellationToken) =>
        OpenDeliveryCoreAsync(id, cancellationToken);

    /// <summary>Opens a preference.</summary>
    /// <param name="id">The preference.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked preference (the request now runs in its company), or null when it does not exist.</returns>
    public Task<NotificationPreference?> OpenPreferenceAsync(Guid id, CancellationToken cancellationToken) =>
        OpenPreferenceCoreAsync(id, cancellationToken);

    private async Task<ScheduledReportDelivery?> OpenDeliveryCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var found = (await crossDeliveries.ListAsync(d => d.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (found?.TenantId is not { } tenantId)
        {
            return null;
        }

        tenants.SetTenant(tenantId);
        return await deliveries.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<NotificationPreference?> OpenPreferenceCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var found = (await crossPreferences.ListAsync(p => p.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (found?.TenantId is not { } tenantId)
        {
            return null;
        }

        tenants.SetTenant(tenantId);
        return await preferences.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
    }
}
