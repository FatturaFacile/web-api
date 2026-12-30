// <copyright file="ListDueOmniFallbacksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Handles <see cref="ListDueOmniFallbacksQuery"/>.</summary>
/// <param name="messages">The messages of every company.</param>
/// <param name="accounts">The accounts of every company.</param>
/// <param name="clock">The clock.</param>
public sealed class ListDueOmniFallbacksQueryHandler(ICrossTenantReader<OmniMessage> messages, ICrossTenantReader<OmniMessagingAccount> accounts, IDateTimeProvider clock)
    : IRequestHandler<ListDueOmniFallbacksQuery, IReadOnlyList<OmniFallbackCandidate>>
{
    private const int MaximumDelayMinutes = 1440;

    /// <inheritdoc/>
    public async Task<IReadOnlyList<OmniFallbackCandidate>> Handle(ListDueOmniFallbacksQuery request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var oldest = now.AddMinutes(-MaximumDelayMinutes * 2);
        var waiting = await messages.ListAsync(
            m => m.DeliveryStatus == OmniDeliveryStatuses.Sent && m.Direction == OmniMessageDirections.Outbound && m.SentAt >= oldest,
            cancellationToken).ConfigureAwait(false);
        var candidates = waiting.Where(m => m is { IsDeleted: false, TenantId: not null, AccountId: not null } && OmniFallback.IsEligible(m)).ToList();
        if (candidates.Count == 0)
        {
            return [];
        }

        var ids = candidates.Select(m => m.AccountId!.Value).Distinct().ToArray();
        var delays = (await accounts.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(a => a.Id, a => Math.Clamp(a.FallbackDelayMinutes, 1, MaximumDelayMinutes));
        return
        [
            .. candidates
                .Where(m => delays.TryGetValue(m.AccountId!.Value, out var delay) && m.SentAt <= now.AddMinutes(-delay))
                .Select(m => new OmniFallbackCandidate(m.TenantId!.Value, m.Id)),
        ];
    }
}
