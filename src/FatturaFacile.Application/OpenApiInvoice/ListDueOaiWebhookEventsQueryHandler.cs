// <copyright file="ListDueOaiWebhookEventsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ListDueOaiWebhookEventsQuery"/>.</summary>
/// <param name="events">The callbacks.</param>
/// <param name="clock">The clock.</param>
public sealed class ListDueOaiWebhookEventsQueryHandler(IRepository<OaiWebhookEvent> events, IDateTimeProvider clock)
    : IRequestHandler<ListDueOaiWebhookEventsQuery, IReadOnlyList<Guid>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<Guid>> Handle(ListDueOaiWebhookEventsQuery request, CancellationToken cancellationToken) => HandleCoreAsync(cancellationToken);

    private async Task<IReadOnlyList<Guid>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var waiting = await events.ListAsync(
            e => e.Status == OaiWebhookStatuses.Received || e.Status == OaiWebhookStatuses.Failed,
            cancellationToken).ConfigureAwait(false);
        return
        [
            .. waiting.Where(e => string.Equals(e.Status, OaiWebhookStatuses.Received, StringComparison.Ordinal) || OaiCallbackRetries.IsDue(e.Attempts, e.UpdatedAt, now))
                .OrderBy(e => e.ReceivedAt).ThenBy(e => e.Id).Select(e => e.Id),
        ];
    }
}
