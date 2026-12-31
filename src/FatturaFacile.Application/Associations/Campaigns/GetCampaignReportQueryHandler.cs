// <copyright file="GetCampaignReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Campaigns;

/// <summary>Handles <see cref="GetCampaignReportQuery"/>.</summary>
/// <param name="campaigns">The campaigns.</param>
/// <param name="donations">The donations.</param>
/// <param name="expenses">The campaign expenses.</param>
/// <param name="reimbursements">The reimbursements.</param>
public sealed class GetCampaignReportQueryHandler(IRepository<AssociationCampaign> campaigns, IRepository<AssociationDonation> donations, IRepository<AssociationCampaignExpense> expenses, IRepository<AssociationReimbursement> reimbursements) : IRequestHandler<GetCampaignReportQuery, CampaignReportDto>
{
    /// <inheritdoc/>
    public Task<CampaignReportDto> Handle(GetCampaignReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CampaignReportDto> HandleCoreAsync(GetCampaignReportQuery request, CancellationToken cancellationToken)
    {
        var campaign = await campaigns.GetByIdAsync(request.CampaignId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Campaign not found.");
        var given = await donations.ListAsync(d => d.CampaignId == campaign.Id && d.Status == "recorded", cancellationToken).ConfigureAwait(false);
        var costs = await expenses.ListAsync(e => e.CampaignId == campaign.Id, cancellationToken).ConfigureAwait(false);
        var refunds = await reimbursements.ListAsync(r => r.CampaignId == campaign.Id && r.Status == "paid", cancellationToken).ConfigureAwait(false);

        var money = given.Where(d => string.Equals(d.Kind, "money", StringComparison.Ordinal)).Sum(d => d.Amount);
        var totalCosts = costs.Sum(e => e.Amount);
        var totalRefunds = refunds.Sum(r => r.Amount);
        IReadOnlyList<CampaignReportLineDto> lines =
        [
            .. given.Select(d => new CampaignReportLineDto(d.ReceivedOn, "donation_" + d.Kind, d.Purpose ?? string.Empty, d.Amount))
                .Concat(costs.Select(e => new CampaignReportLineDto(e.IncurredOn, "expense", e.Description, -e.Amount)))
                .Concat(refunds.Select(r => new CampaignReportLineDto(r.PaidOn, "reimbursement", r.Description, -r.Amount)))
                .OrderBy(l => l.Date),
        ];

        return new CampaignReportDto(
            new CampaignReportHeaderDto(campaign.Id, campaign.Code, campaign.Name, campaign.Kind, campaign.StartsOn, campaign.EndsOn),
            new CampaignReportDonationsDto(given.Count, money, given.Where(d => string.Equals(d.Kind, "in_kind", StringComparison.Ordinal)).Sum(d => d.Amount)),
            totalCosts,
            totalRefunds,
            money - totalCosts - totalRefunds,
            lines);
    }
}
