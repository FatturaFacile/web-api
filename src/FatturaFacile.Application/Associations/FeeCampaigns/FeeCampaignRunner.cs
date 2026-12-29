// <copyright file="FeeCampaignRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Buffers.Binary;
using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using ITranslator = FatturaFacile.Application.Abstractions.ITranslator;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>
/// Charges the pending and failed items of a campaign, one commit per member: the fee assignment and the item are saved
/// together, so a member is never charged twice. No document is issued here: the posted document of a fee is created when
/// it is paid and is always excluded from SDI.
/// </summary>
/// <param name="items">The items.</param>
/// <param name="instalments">The instalments.</param>
/// <param name="planner">The planner.</param>
/// <param name="fees">The fee assigner.</param>
/// <param name="paymentLinks">The payment links.</param>
/// <param name="totals">The totals.</param>
/// <param name="translator">The translator of the failures.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class FeeCampaignRunner(
    IRepository<AssociationFeeCampaignItem> items,
    IRepository<AssociationFeeInstalment> instalments,
    FeeCampaignPlanner planner,
    AssociationFeeAssigner fees,
    AssociationPaymentLinkOpener paymentLinks,
    FeeCampaignTotals totals,
    ITranslator translator,
    IUnitOfWork unitOfWork)
{
    /// <summary>Runs a started campaign and closes it. Calling it again charges only what is still open.</summary>
    /// <param name="campaign">The tracked campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RunAsync(AssociationFeeCampaign campaign, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(campaign);
        return RunCoreAsync(campaign, cancellationToken);
    }

    private static string Reference(AssociationFeeCampaign campaign, AssociationFeeCampaignItem item, int position)
    {
        Span<byte> key = stackalloc byte[32];
        _ = campaign.Id.TryWriteBytes(key);
        _ = item.MemberId.TryWriteBytes(key[16..]);
        var digest = BinaryPrimitives.ReadUInt64BigEndian(SHA256.HashData(key)) % 1_000_000_000_000UL;
        return string.Create(CultureInfo.InvariantCulture, $"{campaign.FiscalYear}{position:00000}{digest:000000000000}");
    }

    private async Task RunCoreAsync(AssociationFeeCampaign campaign, CancellationToken cancellationToken)
    {
        var candidates = (await planner.CandidatesAsync(campaign.FiscalYear, FeeCampaignDto.TypeIds(campaign), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Member.Id);
        var rows = (await items.ListAsync(i => i.CampaignId == campaign.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(i => i.Id)
            .ToList();

        for (var index = 0; index < rows.Count; index++)
        {
            if (rows[index].Status is not (AssociationFeeCampaignItem.PendingStatus or AssociationFeeCampaignItem.FailedStatus))
            {
                continue;
            }

            // Reloaded tracked: the status read now is the one the save checks.
            var item = await items.GetByIdAsync(rows[index].Id, cancellationToken).ConfigureAwait(false);
            if (item is null || item.Status is not (AssociationFeeCampaignItem.PendingStatus or AssociationFeeCampaignItem.FailedStatus))
            {
                continue;
            }

            await ChargeAsync(campaign, item, candidates.GetValueOrDefault(item.MemberId), index + 1, cancellationToken).ConfigureAwait(false);
            items.Update(item);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await OpenPaymentLinkAsync(item, cancellationToken).ConfigureAwait(false);
        }

        _ = await totals.RefreshAsync(campaign, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task OpenPaymentLinkAsync(AssociationFeeCampaignItem item, CancellationToken cancellationToken)
    {
        if (item.FeeAssignmentId is not { } assignmentId || !string.Equals(item.PaymentChannel, FeeCampaignChannels.Stripe, StringComparison.Ordinal))
        {
            return;
        }

        // Opened after the charge is committed: a fee stays charged even if the link fails and can be asked again.
        var schedule = await instalments.ListAsync(i => i.FeeAssignmentId == assignmentId, cancellationToken).ConfigureAwait(false);
        if (schedule.OrderBy(i => i.Sequence).FirstOrDefault() is { } first)
        {
            _ = await paymentLinks.OpenAsync(first, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task ChargeAsync(
        AssociationFeeCampaign campaign,
        AssociationFeeCampaignItem item,
        FeeCampaignCandidate? candidate,
        int position,
        CancellationToken cancellationToken)
    {
        if (candidate?.Plan is not { } plan)
        {
            item.Status = AssociationFeeCampaignItem.FailedStatus;
            item.FailureReason = await translator.TranslateAsync("associations.nonprofit.item_membership_missing", locale: null, parameters: null, cancellationToken).ConfigureAwait(false)
                ?? "The member no longer has an active membership with a fee plan.";
            return;
        }

        var assignment = await fees.AssignAsync(
            candidate.Member,
            plan,
            candidate.Membership.Id,
            campaign.DueDate,
            campaign.DueDate.AddYears(1).AddDays(-1),
            new AssociationFeeOverrides(),
            cancellationToken).ConfigureAwait(false);
        item.FeeAssignmentId = assignment.Id;
        item.BaseAmount = assignment.GrossAmount;
        item.DiscountAmount = assignment.DiscountAmount;
        item.FinalAmount = assignment.NetAmount;
        item.PaymentReference = string.Equals(item.PaymentChannel, FeeCampaignChannels.SwissQrBill, StringComparison.Ordinal)
            ? Reference(campaign, item, position)
            : null;
        item.Status = AssociationFeeCampaignItem.InvoicedStatus;
        item.FailureReason = null;
    }
}
