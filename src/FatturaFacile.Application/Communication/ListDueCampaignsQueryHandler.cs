// <copyright file="ListDueCampaignsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ListDueCampaignsQuery"/>.</summary>
/// <param name="campaigns">The campaigns of every company.</param>
/// <param name="clock">The clock.</param>
public sealed class ListDueCampaignsQueryHandler(ICrossTenantReader<CommunicationCampaign> campaigns, TimeProvider clock)
    : IRequestHandler<ListDueCampaignsQuery, IReadOnlyList<DueCampaign>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<DueCampaign>> Handle(ListDueCampaignsQuery request, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var due = await campaigns.ListAsync(
            c => c.Status == CampaignStatuses.Scheduled && c.ScheduledAt <= now && c.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        return [.. due.Where(c => c.TenantId is not null).OrderBy(c => c.ScheduledAt).Select(c => new DueCampaign(c.TenantId!.Value, c.Id))];
    }
}
