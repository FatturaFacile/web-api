// <copyright file="GetFeeCampaignQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Handles <see cref="GetFeeCampaignQuery"/>. A started campaign is refreshed from what was paid meanwhile.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="campaigns">The campaigns.</param>
/// <param name="totals">The totals.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GetFeeCampaignQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFeeCampaign> campaigns,
    FeeCampaignTotals totals,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetFeeCampaignQuery, FeeCampaignSummaryDto>
{
    /// <inheritdoc/>
    public Task<FeeCampaignSummaryDto> Handle(GetFeeCampaignQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FeeCampaignSummaryDto> HandleCoreAsync(GetFeeCampaignQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var campaign = await FeeCampaignLookup.RequireAsync(campaigns, request.Id, cancellationToken).ConfigureAwait(false);
        var byStatus = new Dictionary<string, int>(StringComparer.Ordinal);
        if (!string.Equals(campaign.Status, AssociationFeeCampaign.DraftStatus, StringComparison.Ordinal))
        {
            var rows = await totals.RefreshAsync(campaign, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            byStatus = rows.GroupBy(i => i.Status, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        }

        var progress = campaign.MembersCount == 0 ? 0 : campaign.ProcessedCount * 100 / campaign.MembersCount;
        var rate = campaign.TotalBilledAmount > 0m
            ? Math.Round(campaign.TotalCollectedAmount / campaign.TotalBilledAmount * 100m, 2, MidpointRounding.ToZero)
            : 0m;
        return new FeeCampaignSummaryDto(FeeCampaignDto.From(campaign), byStatus, progress, rate);
    }
}
