// <copyright file="StartFeeCampaignCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Handles <see cref="StartFeeCampaignCommand"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="campaigns">The campaigns.</param>
/// <param name="items">The items.</param>
/// <param name="planner">The planner.</param>
/// <param name="runner">The runner.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class StartFeeCampaignCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationFeeCampaign> campaigns,
    IRepository<AssociationFeeCampaignItem> items,
    FeeCampaignPlanner planner,
    FeeCampaignRunner runner,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<StartFeeCampaignCommand, FeeCampaignDto>
{
    /// <inheritdoc/>
    public Task<FeeCampaignDto> Handle(StartFeeCampaignCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FeeCampaignDto> HandleCoreAsync(StartFeeCampaignCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        var campaign = await FeeCampaignLookup.RequireAsync(campaigns, request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(campaign.Status, AssociationFeeCampaign.DraftStatus, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_finance.fee_campaign_not_draft", "The campaign has already been started.");
        }

        var rows = await planner.RowsAsync(campaign.FiscalYear, campaign.DueDate, FeeCampaignDto.TypeIds(campaign), cancellationToken).ConfigureAwait(false);
        if (rows.Count == 0)
        {
            throw AssociationErrors.RuleViolation("association_finance.fee_campaign_no_members", "No active member has a fee to bill for the chosen year.");
        }

        // The status change and the items are one commit: a concurrent start is refused as a whole.
        foreach (var row in rows)
        {
            await items.AddAsync(
                new AssociationFeeCampaignItem
                {
                    CampaignId = campaign.Id,
                    MemberId = row.MemberId,
                    BaseAmount = row.BaseAmount,
                    DiscountAmount = row.DiscountAmount,
                    FinalAmount = row.FinalAmount,
                    PaymentChannel = campaign.PaymentChannel,
                    Status = row.Status,
                    WaiveReason = row.WaiveReason,
                },
                cancellationToken).ConfigureAwait(false);
        }

        campaign.Status = AssociationFeeCampaign.ProcessingStatus;
        campaign.MembersCount = rows.Count;
        campaign.StartedAt = timeProvider.GetUtcNow().UtcDateTime;
        campaigns.Update(campaign);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await runner.RunAsync(campaign, cancellationToken).ConfigureAwait(false);
        return FeeCampaignDto.From(campaign);
    }
}
