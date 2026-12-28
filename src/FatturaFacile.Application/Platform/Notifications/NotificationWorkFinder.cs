// <copyright file="NotificationWorkFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Finds, across companies, where the background worker has something to do.</summary>
/// <param name="deliveries">The register of every company.</param>
/// <param name="rules">The rules of every company.</param>
/// <param name="clock">The clock.</param>
public sealed class NotificationWorkFinder(ICrossTenantReader<NotificationDelivery> deliveries, ICrossTenantReader<NotificationAlertRule> rules, IDateTimeProvider clock)
{
    /// <summary>Gets the companies with a held message that is due.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The companies.</returns>
    public async Task<IReadOnlyList<Guid>> WithDueDeliveriesAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var due = await deliveries.ListAsync(d => d.Status == NotificationDeliveryStatuses.Queued && d.DueAt <= now, cancellationToken).ConfigureAwait(false);
        return [.. due.Where(d => !d.IsDeleted && d.TenantId is not null).Select(d => d.TenantId!.Value).Distinct()];
    }

    /// <summary>Gets the companies with an active alert rule.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The companies.</returns>
    public async Task<IReadOnlyList<Guid>> WithActiveRulesAsync(CancellationToken cancellationToken)
    {
        var active = await rules.ListAsync(r => r.IsActive, cancellationToken).ConfigureAwait(false);
        return [.. active.Where(r => !r.IsDeleted && r.TenantId is not null).Select(r => r.TenantId!.Value).Distinct()];
    }
}
