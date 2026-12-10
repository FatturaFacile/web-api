// <copyright file="ReportQueue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Reports.Common;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Reports.DailySummary;

/// <summary>
/// Queues an on-demand report for a user (Laravel "ProcessScheduledReportChunkJob::dispatch" with "forceOnDemand"): the user
/// preference is created when missing, and the delivery is recorded as queued with its audit entry. The caller saves the unit
/// of work. Sending the mail is the job of the mail worker, which this API does not run yet.
/// </summary>
/// <param name="preferences">The preferences.</param>
/// <param name="deliveries">The deliveries.</param>
/// <param name="reader">The settings reader.</param>
/// <param name="audit">The audit trail writer.</param>
/// <param name="clock">The clock.</param>
public sealed class ReportQueue(
    IRepository<NotificationPreference> preferences,
    IRepository<ScheduledReportDelivery> deliveries,
    ReportSettingsReader reader,
    ReportAuditWriter audit,
    IDateTimeProvider clock)
{
    /// <summary>Queues a report.</summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="userId">The recipient user.</param>
    /// <param name="email">The recipient address.</param>
    /// <param name="isTest">Whether it is a test report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the delivery and its audit entry are tracked.</returns>
    public Task QueueAsync(Guid tenantId, Guid userId, string email, bool isTest, CancellationToken cancellationToken) =>
        QueueCoreAsync(tenantId, userId, email, isTest, cancellationToken);

    private async Task<NotificationPreference> EnsurePreferenceAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken)
    {
        var existing = (await preferences.ListAsync(p => p.TenantId == tenantId && p.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var tracked = existing is null ? null : await preferences.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false);
        if (tracked is not null)
        {
            return tracked;
        }

        var tenant = await reader.FindTenantAsync(tenantId, cancellationToken).ConfigureAwait(false);
        var settings = await reader.SettingsAsync(tenantId, tenant, cancellationToken).ConfigureAwait(false);
        var created = (await reader.PreferenceAsync(tenantId, userId, settings.Value, tenant, cancellationToken).ConfigureAwait(false)).Value;
        await preferences.AddAsync(created, cancellationToken).ConfigureAwait(false);
        return created;
    }

    private async Task QueueCoreAsync(Guid tenantId, Guid userId, string email, bool isTest, CancellationToken cancellationToken)
    {
        var preference = await EnsurePreferenceAsync(tenantId, userId, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var periodKey = (isTest ? "test-" : "manual-") + now.ToString("yyyy-MM-dd-HH-mm-ss", CultureInfo.InvariantCulture);
        var delivery = new ScheduledReportDelivery(userId, preference.Id, email, preference.Frequency, periodKey, preference.Language, isTest)
        {
            QueuedAt = now,
        };
        await deliveries.AddAsync(delivery, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(
            new ReportAuditEntry(ReportAuditEvents.ReportQueued)
            {
                UserId = userId,
                DeliveryId = delivery.Id,
                RecipientEmail = email,
                PeriodKey = periodKey,
                Metadata = new Dictionary<string, object?>(StringComparer.Ordinal) { ["is_test"] = isTest },
            },
            cancellationToken).ConfigureAwait(false);
    }
}
