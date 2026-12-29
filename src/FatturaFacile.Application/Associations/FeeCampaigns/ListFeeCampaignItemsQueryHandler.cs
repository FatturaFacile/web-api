// <copyright file="ListFeeCampaignItemsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Handles <see cref="ListFeeCampaignItemsQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="campaigns">The campaigns.</param>
/// <param name="items">The items.</param>
/// <param name="members">The members.</param>
/// <param name="names">The names.</param>
public sealed class ListFeeCampaignItemsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFeeCampaign> campaigns,
    IRepository<AssociationFeeCampaignItem> items,
    IRepository<AssociationMember> members,
    FeeCampaignMemberNames names)
    : IRequestHandler<ListFeeCampaignItemsQuery, FeeCampaignItemsDto>
{
    /// <inheritdoc/>
    public Task<FeeCampaignItemsDto> Handle(ListFeeCampaignItemsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FeeCampaignItemsDto> HandleCoreAsync(ListFeeCampaignItemsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var campaign = await FeeCampaignLookup.RequireAsync(campaigns, request.CampaignId, cancellationToken).ConfigureAwait(false);
        var rows = (await items.ListAsync(i => i.CampaignId == campaign.Id, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Id).ToList();
        var ids = rows.ConvertAll(i => i.MemberId);
        var people = await members.ListAsync(m => ids.Contains(m.Id), cancellationToken).ConfigureAwait(false);
        var cards = await names.ByMemberAsync([.. people], cancellationToken).ConfigureAwait(false);
        return new FeeCampaignItemsDto(
            [
                .. rows.Select(i => new FeeCampaignItemDto(
                    i.Id,
                    i.MemberId,
                    cards.GetValueOrDefault(i.MemberId)?.DisplayName ?? string.Empty,
                    i.BaseAmount,
                    i.DiscountAmount,
                    i.FinalAmount,
                    i.PaymentChannel,
                    i.Status,
                    i.WaiveReason,
                    i.FailureReason)),
            ],
            new FeeCampaignTotalsDto(
                campaign.TotalBilledAmount,
                campaign.TotalCollectedAmount,
                rows.Count(i => string.Equals(i.Status, AssociationFeeCampaignItem.WaivedStatus, StringComparison.Ordinal)),
                rows.Count(i => string.Equals(i.Status, AssociationFeeCampaignItem.FailedStatus, StringComparison.Ordinal))));
    }
}
