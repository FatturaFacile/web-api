// <copyright file="ListDonationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>Handles <see cref="ListDonationsQuery"/>.</summary>
/// <param name="donations">The donations.</param>
/// <param name="receipts">The receipts.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="protector">The field protection.</param>
public sealed class ListDonationsQueryHandler(
    IRepository<AssociationDonation> donations,
    IRepository<AssociationDonationReceipt> receipts,
    IGridQuery grid,
    ISecretProtector protector)
    : IRequestHandler<ListDonationsQuery, GridResult<DonationDto>>
{
    private static readonly GridColumnMap<AssociationDonation> Columns = new GridColumnMap<AssociationDonation>()
        .Add("received_on", x => x.ReceivedOn)
        .Add("amount", x => x.Amount)
        .Add("kind", x => x.Kind)
        .Add("status", x => x.Status)
        .Add("campaign_id", x => x.CampaignId)
        .Add("donor_id", x => x.DonorId);

    /// <inheritdoc/>
    public Task<GridResult<DonationDto>> Handle(ListDonationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DonationDto>> HandleCoreAsync(ListDonationsQuery request, CancellationToken cancellationToken)
    {
        var source = donations.Query();
        if (request.Year is { } year and > 0 and < 10000)
        {
            var first = new DateOnly(year, 1, 1);
            var last = new DateOnly(year, 12, 31);
            source = source.Where(d => d.ReceivedOn >= first && d.ReceivedOn <= last);
        }

        if (request.CampaignId is { } campaignId)
        {
            source = source.Where(d => d.CampaignId == campaignId);
        }

        if (request.DonorId is { } donorId)
        {
            source = source.Where(d => d.DonorId == donorId);
        }

        var result = await grid.ExecuteAsync(
            source.OrderByDescending(d => d.ReceivedOn).ThenByDescending(d => d.Id),
            Columns,
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        var ids = result.Page?.Items.Select(d => d.Id).ToList() ?? [];
        var issued = ids.Count == 0 ? [] : await receipts.ListAsync(r => ids.Contains(r.DonationId), cancellationToken).ConfigureAwait(false);
        var byDonation = issued.ToLookup(r => r.DonationId);
        return result.Map(d => DonationMapping.ToDto(d, byDonation[d.Id], protector));
    }
}
