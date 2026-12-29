// <copyright file="FeeCampaignTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Recomputes the totals and the status of a campaign from its items and from what was paid on the instalments.</summary>
/// <param name="items">The items.</param>
/// <param name="instalments">The instalments.</param>
/// <param name="campaigns">The campaigns.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class FeeCampaignTotals(
    IRepository<AssociationFeeCampaignItem> items,
    IRepository<AssociationFeeInstalment> instalments,
    IRepository<AssociationFeeCampaign> campaigns,
    TimeProvider timeProvider)
{
    /// <summary>Refreshes a campaign that was started. The caller saves the changes.</summary>
    /// <param name="campaign">The tracked campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items of the campaign.</returns>
    public Task<IReadOnlyList<AssociationFeeCampaignItem>> RefreshAsync(AssociationFeeCampaign campaign, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        return RefreshCoreAsync(campaign, cancellationToken);
    }

    private async Task<IReadOnlyList<AssociationFeeCampaignItem>> RefreshCoreAsync(AssociationFeeCampaign campaign, CancellationToken cancellationToken)
    {
        var rows = await items.ListAsync(i => i.CampaignId == campaign.Id, cancellationToken).ConfigureAwait(false);
        var assignmentIds = rows.Where(i => i.FeeAssignmentId != null).Select(i => i.FeeAssignmentId!.Value).ToList();
        var schedule = (await instalments.ListAsync(i => assignmentIds.Contains(i.FeeAssignmentId), cancellationToken).ConfigureAwait(false))
            .ToLookup(i => i.FeeAssignmentId);
        var billed = 0m;
        var collected = 0m;

        foreach (var item in rows)
        {
            if (item.Status is not (AssociationFeeCampaignItem.InvoicedStatus or AssociationFeeCampaignItem.PaidStatus))
            {
                continue;
            }

            var own = item.FeeAssignmentId is { } assignmentId ? schedule[assignmentId].ToList() : [];
            billed += item.FinalAmount;
            collected += own.Sum(i => i.PaidAmount);
            var settled = own.Count > 0 && own.TrueForAll(i => string.Equals(i.Status, AssociationFeeInstalment.PaidStatus, StringComparison.Ordinal));
            var status = settled ? AssociationFeeCampaignItem.PaidStatus : AssociationFeeCampaignItem.InvoicedStatus;
            if (!string.Equals(item.Status, status, StringComparison.Ordinal)
                && await items.GetByIdAsync(item.Id, cancellationToken).ConfigureAwait(false) is { } tracked)
            {
                tracked.Status = status;
                items.Update(tracked);
                item.Status = status;
            }
        }

        var open = rows.Count(i => string.Equals(i.Status, AssociationFeeCampaignItem.PendingStatus, StringComparison.Ordinal));
        var failed = rows.Count(i => string.Equals(i.Status, AssociationFeeCampaignItem.FailedStatus, StringComparison.Ordinal));
        var closed = failed > 0 ? AssociationFeeCampaign.PartiallyFailedStatus : AssociationFeeCampaign.CompletedStatus;
        campaign.Status = open > 0 ? AssociationFeeCampaign.ProcessingStatus : closed;
        campaign.ProcessedCount = rows.Count - open;
        campaign.GeneratedInvoicesCount = rows.Count(i => string.Equals(i.Status, AssociationFeeCampaignItem.InvoicedStatus, StringComparison.Ordinal)
            || string.Equals(i.Status, AssociationFeeCampaignItem.PaidStatus, StringComparison.Ordinal));
        campaign.TotalBilledAmount = billed;
        campaign.TotalCollectedAmount = collected;
        campaign.FinishedAt = open > 0 ? null : campaign.FinishedAt ?? timeProvider.GetUtcNow().UtcDateTime;
        campaigns.Update(campaign);
        return rows;
    }
}
