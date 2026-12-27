// <copyright file="CampaignRunner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Communication;

/// <summary>
/// Sends a campaign: claims it, writes the audience to the send log, then writes to each recipient that may still receive
/// it. Providers are called outside any transaction, and a started send runs to its end even when the caller goes away.
/// </summary>
/// <param name="rules">The campaign rules.</param>
/// <param name="audience">The audience rules.</param>
/// <param name="preferences">The preference rules.</param>
/// <param name="recipients">The send log.</param>
/// <param name="dispatcher">The dispatcher.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CampaignRunner(
    CommunicationCampaigns rules,
    CampaignAudience audience,
    ContactPreferences preferences,
    IRepository<CampaignRecipient> recipients,
    CommunicationDispatcher dispatcher,
    TimeProvider clock,
    IUnitOfWork unitOfWork)
{
    private const string ChannelDisabled = "channel_disabled";

    private const int MaxSubjectLength = 255;

    /// <summary>Sends a draft or scheduled campaign.</summary>
    /// <param name="id">The campaign.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The campaign with its counters.</returns>
    public async Task<CampaignDto> RunAsync(Guid id, CancellationToken cancellationToken)
    {
        var campaign = await rules.RequireEditableAsync(id, cancellationToken).ConfigureAwait(false);
        var members = await audience.MembersAsync(campaign, cancellationToken).ConfigureAwait(false);

        // The lock version lets only one sender move the campaign on; the other gets a conflict.
        campaign.Status = CampaignStatuses.Sending;
        campaign.StartedAt = clock.GetUtcNow().UtcDateTime;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var log = new List<(CampaignMember Member, CampaignRecipient Recipient)>(members.Count);
        try
        {
            foreach (var member in members)
            {
                CampaignRecipient recipient = new()
                {
                    CampaignId = campaign.Id,
                    ContactId = member.Contact.Id,
                    Address = member.Address,
                    Status = member.SuppressionReason is null ? CampaignRecipientStatuses.Pending : CampaignRecipientStatuses.Suppressed,
                    SuppressionReason = member.SuppressionReason,
                };
                await recipients.AddAsync(recipient, CancellationToken.None).ConfigureAwait(false);
                log.Add((member, recipient));
            }

            _ = await unitOfWork.SaveChangesAsync(CancellationToken.None).ConfigureAwait(false);
            await DeliverAsync(campaign, log, CancellationToken.None).ConfigureAwait(false);
        }
        finally
        {
            campaign.Status = CampaignStatuses.Completed;
            campaign.CompletedAt = clock.GetUtcNow().UtcDateTime;
            campaign.RecipientsCount = log.Count;
            campaign.SentCount = log.Count(l => string.Equals(l.Recipient.Status, CampaignRecipientStatuses.Sent, StringComparison.Ordinal));
            campaign.FailedCount = log.Count(l => string.Equals(l.Recipient.Status, CampaignRecipientStatuses.Failed, StringComparison.Ordinal));
            campaign.SuppressedCount = log.Count(l => string.Equals(l.Recipient.Status, CampaignRecipientStatuses.Suppressed, StringComparison.Ordinal));
            _ = await unitOfWork.SaveChangesAsync(CancellationToken.None).ConfigureAwait(false);
        }

        return rules.Present(campaign);
    }

    private static Dictionary<string, string> Variables(CommunicationCampaign campaign, Contact contact, DateTime now)
    {
        var company = contact.CompanyName ?? string.Empty;
        var person = $"{contact.FirstName} {contact.LastName}".Trim();
        return new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["name"] = company.Length > 0 ? company : person,
            ["first_name"] = contact.FirstName ?? string.Empty,
            ["last_name"] = contact.LastName ?? string.Empty,
            ["company_name"] = company,
            ["email"] = contact.Email ?? string.Empty,
            ["phone"] = contact.Phone ?? string.Empty,
            ["campaign_name"] = campaign.Name,
            ["date"] = now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
        };
    }

    private async Task DeliverAsync(
        CommunicationCampaign campaign, List<(CampaignMember Member, CampaignRecipient Recipient)> log, CancellationToken cancellationToken)
    {
        var pending = log.Where(l => string.Equals(l.Recipient.Status, CampaignRecipientStatuses.Pending, StringComparison.Ordinal)).ToList();
        CommunicationChannelSetting? setting;
        try
        {
            setting = await dispatcher.SettingAsync(campaign.Channel, cancellationToken).ConfigureAwait(false);
        }
        catch (FieldRuleViolationException)
        {
            foreach (var (_, recipient) in pending)
            {
                recipient.Status = CampaignRecipientStatuses.Failed;
                recipient.Error = ChannelDisabled;
            }

            return;
        }

        foreach (var (member, recipient) in pending)
        {
            // An opt-out or a withdrawal that arrives while the campaign runs still wins.
            var blocked = await preferences.BlockReasonsAsync([member.Contact.Id], campaign.Channel, campaign.Purpose, cancellationToken).ConfigureAwait(false);
            if (blocked.TryGetValue(member.Contact.Id, out var reason))
            {
                recipient.Status = CampaignRecipientStatuses.Suppressed;
                recipient.SuppressionReason = reason;
            }
            else
            {
                await SendAsync(campaign, member, recipient, setting, cancellationToken).ConfigureAwait(false);
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task SendAsync(
        CommunicationCampaign campaign,
        CampaignMember member,
        CampaignRecipient recipient,
        CommunicationChannelSetting? setting,
        CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var values = Variables(campaign, member.Contact, now);
        var address = member.Address!;
        if (!CommunicationRules.IsRecipient(campaign.Channel, address))
        {
            recipient.Status = CampaignRecipientStatuses.Failed;
            recipient.Error = "invalid_recipient";
            return;
        }

        var subject = CommunicationText.Fill(campaign.Subject ?? campaign.Name, values, singleLine: true);
        var message = new OutboundMessage(
            campaign.Channel,
            address,
            subject.Length > MaxSubjectLength ? subject[..MaxSubjectLength] : subject,
            CommunicationText.Fill(campaign.Body, values, singleLine: false))
        {
            MessageType = DeliveryMessageTypes.Campaign,
        };
        var attempt = await dispatcher.DispatchAsync(message, setting, cancellationToken).ConfigureAwait(false);
        var failed = string.Equals(attempt.Status, DeliveryStatuses.Failed, StringComparison.Ordinal);
        recipient.Status = failed ? CampaignRecipientStatuses.Failed : CampaignRecipientStatuses.Sent;
        recipient.DeliveryLogId = attempt.Id;
        recipient.Error = failed ? attempt.Error : null;
        recipient.SentAt = failed ? null : now;
    }
}
