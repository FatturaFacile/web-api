// <copyright file="ListDueWebhookDeliveriesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>Handles <see cref="ListDueWebhookDeliveriesQuery"/>, oldest first and capped per pass.</summary>
/// <param name="deliveries">The deliveries.</param>
/// <param name="executor">The query executor.</param>
/// <param name="time">The clock.</param>
public sealed class ListDueWebhookDeliveriesQueryHandler(IRepository<WebhookDelivery> deliveries, IQueryExecutor executor, TimeProvider time)
    : IRequestHandler<ListDueWebhookDeliveriesQuery, IReadOnlyList<Guid>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<Guid>> Handle(ListDueWebhookDeliveriesQuery request, CancellationToken cancellationToken)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var stale = now.AddSeconds(-WebhookPolicy.ClaimTimeoutSeconds);
        var due = deliveries.Query()
            .Where(d => d.Status == WebhookDeliveryStatuses.Pending || d.Status == WebhookDeliveryStatuses.Retrying)
            .Where(d => d.NextAttemptAt <= now && (d.ClaimedAt == null || d.ClaimedAt < stale))
            .OrderBy(d => d.NextAttemptAt)
            .Select(d => d.Id)
            .Take(WebhookPolicy.TenantBatchSize);
        return executor.ToListAsync(due, cancellationToken);
    }
}
