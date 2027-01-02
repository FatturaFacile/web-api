// <copyright file="GetCrmCampaignRoiQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Handles <see cref="GetCrmCampaignRoiQuery"/>.</summary>
/// <param name="campaigns">The campaigns.</param>
/// <param name="members">The members.</param>
public sealed class GetCrmCampaignRoiQueryHandler(IRepository<CrmCampaign> campaigns, IRepository<CrmCampaignMember> members)
    : IRequestHandler<GetCrmCampaignRoiQuery, CrmCampaignRoiDto>
{
    /// <inheritdoc/>
    public Task<CrmCampaignRoiDto> Handle(GetCrmCampaignRoiQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmCampaignRoiDto> HandleCoreAsync(GetCrmCampaignRoiQuery request, CancellationToken cancellationToken)
    {
        var campaign = await campaigns.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CrmCampaign), request.Id);
        var id = campaign.Id;
        var all = await members.ListAsync(m => m.CampaignId == id, cancellationToken).ConfigureAwait(false);
        var roi = campaign.ActualCost > 0
            ? Math.Round((campaign.ActualRevenue - campaign.ActualCost) / campaign.ActualCost * 100m, 2, MidpointRounding.AwayFromZero)
            : 0m;
        return new CrmCampaignRoiDto(
            campaign.BudgetedCost,
            campaign.ActualCost,
            campaign.ExpectedRevenue,
            campaign.ActualRevenue,
            roi,
            all.Count,
            all.Count(m => string.Equals(m.Status, CrmCampaignMemberStatuses.Converted, StringComparison.Ordinal)));
    }
}
