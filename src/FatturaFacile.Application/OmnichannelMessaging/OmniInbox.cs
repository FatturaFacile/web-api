// <copyright file="OmniInbox.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>
/// Applies the events of a verified callback: receipts move delivery states forward, texts land in conversations (an opt-out keyword opts the
/// recipient out) and button taps are recorded.
/// </summary>
/// <param name="messages">The messages.</param>
/// <param name="conversations">The conversation rules.</param>
/// <param name="contacts">The contact finder.</param>
/// <param name="consents">The consent register.</param>
/// <param name="lines">The audit lines.</param>
/// <param name="country">The company country.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107", Justification = "One collaborator per concern.")]
public sealed class OmniInbox(
    IRepository<OmniMessage> messages,
    OmniConversations conversations,
    OmniContactMatcher contacts,
    OmniConsents consents,
    OmniSystemLines lines,
    OmniTenantCountry country,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Applies the events, saving after each.</summary>
    /// <param name="account">The account.</param>
    /// <param name="events">The events.</param>
    /// <param name="duplicate">Whether this body was applied before: then only an opt-out without identifier is still honoured.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What changed and what is left to do.</returns>
    public Task<OmniInboxBatch> ApplyAsync(OmniMessagingAccount account, IReadOnlyList<OmniInboundEvent> events, bool duplicate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(events);
        return ApplyCoreAsync(account, events, duplicate, cancellationToken);
    }

    private static bool ReachedTheCustomer(OmniMessage message) =>
        !message.IsSystem && (string.Equals(message.DeliveryStatus, OmniDeliveryStatuses.Sent, StringComparison.Ordinal)
            || OmniDeliveryProgress.IsDeliveredOrBeyond(message.DeliveryStatus));

    private async Task<OmniInboxBatch> ApplyCoreAsync(OmniMessagingAccount account, IReadOnlyList<OmniInboundEvent> events, bool duplicate, CancellationToken cancellationToken)
    {
        var processed = 0;
        List<OmniFollowUp> followUps = [];
        foreach (var inbound in events)
        {
            var changed = false;
            if (string.Equals(inbound.Kind, OmniInboundKinds.Status, StringComparison.Ordinal))
            {
                changed = !duplicate && await StatusAsync(account, inbound, followUps, cancellationToken).ConfigureAwait(false);
            }
            else if (!duplicate || (inbound.ExternalId is null && OmniOptOutKeywords.Matches(inbound.Text, OmniAccounts.EffectiveKeywords(account.OptOutKeywords))))
            {
                changed = await ReceiveAsync(account, inbound, duplicate, followUps, cancellationToken).ConfigureAwait(false);
            }

            processed += changed ? 1 : 0;
        }

        return new OmniInboxBatch(processed, duplicate, followUps);
    }

    private async Task<bool> StatusAsync(OmniMessagingAccount account, OmniInboundEvent inbound, List<OmniFollowUp> followUps, CancellationToken cancellationToken)
    {
        var (accountId, externalId) = (account.Id, inbound.ExternalId);
        var rows = await messages.ListAsync(m => m.AccountId == accountId && m.ExternalMessageId == externalId && m.Direction == OmniMessageDirections.Outbound, cancellationToken).ConfigureAwait(false);
        if (externalId is null || rows.Count == 0 || await messages.GetByIdAsync(rows[0].Id, cancellationToken).ConfigureAwait(false) is not { } message)
        {
            return false;
        }

        if (!OmniDeliveryProgress.Apply(message, inbound.Status!, Clamp(inbound.At), inbound.FailureReason))
        {
            return false;
        }

        messages.Update(message);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (string.Equals(message.DeliveryStatus, OmniDeliveryStatuses.Failed, StringComparison.Ordinal))
        {
            followUps.Add(new OmniFollowUp(FailedMessageId: message.Id));
        }

        return true;
    }

    private async Task<bool> ReceiveAsync(OmniMessagingAccount account, OmniInboundEvent inbound, bool duplicate, List<OmniFollowUp> followUps, CancellationToken cancellationToken)
    {
        var button = string.Equals(inbound.Kind, OmniInboundKinds.Button, StringComparison.Ordinal);
        if ((button && string.IsNullOrEmpty(inbound.ButtonId)) || await IsKnownAsync(account.Id, inbound.ExternalId, cancellationToken).ConfigureAwait(false))
        {
            return false;
        }

        var company = await country.GetAsync(cancellationToken).ConfigureAwait(false);
        var telegram = OmniChannelTypes.IsTelegram(account.ChannelType);
        var phone = telegram || string.IsNullOrEmpty(inbound.From)
            ? null
            : OmniPhoneNumbers.Normalize(inbound.From, company) ?? OmniPhoneNumbers.Normalize("+" + inbound.From.TrimStart('+'), company);
        var chat = telegram ? inbound.From : null;
        var key = OmniConsents.Key(phone, chat);
        if (key is null)
        {
            return false;
        }

        var text = (inbound.Text ?? inbound.ButtonId ?? string.Empty).Trim();
        var family = OmniChannelTypes.Family(account.ChannelType);
        var optOut = !button && OmniOptOutKeywords.Matches(text, OmniAccounts.EffectiveKeywords(account.OptOutKeywords));
        if (duplicate && (await consents.FindAsync(key, family, cancellationToken).ConfigureAwait(false))?.OptedOutAt is not null)
        {
            return false;
        }

        var recipient = new OmniRecipient(phone, chat, phone is null ? null : (await contacts.FindAsync(phone, company, cancellationToken).ConfigureAwait(false))?.Id);
        var thread = await conversations.FindReferencedAsync(account.Id, inbound.ReferencedExternalId, recipient, cancellationToken).ConfigureAwait(false)
            ?? await conversations.FindOrCreateAsync(account, recipient, cancellationToken).ConfigureAwait(false);
        await RecordAsync(thread, account, inbound, text, cancellationToken).ConfigureAwait(false);
        if (optOut)
        {
            await consents.OptOutByKeywordAsync(key, family, text, thread.ContactId, cancellationToken).ConfigureAwait(false);
            var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["keyword"] = text.ToUpperInvariant() };
            await lines.AddAsync(thread, "opted_out", parameters, cancellationToken).ConfigureAwait(false);
        }

        await MarkRepliedAsync(thread.Id, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (button)
        {
            followUps.Add(new OmniFollowUp(thread.Id, inbound.ButtonId));
        }

        return true;
    }

    private async Task<bool> IsKnownAsync(Guid accountId, string? externalId, CancellationToken cancellationToken) =>
        externalId is not null
        && await messages.AnyAsync(m => m.AccountId == accountId && m.ExternalMessageId == externalId && m.Direction == OmniMessageDirections.Inbound, cancellationToken).ConfigureAwait(false);

    private async Task RecordAsync(OmniConversationThread thread, OmniMessagingAccount account, OmniInboundEvent inbound, string text, CancellationToken cancellationToken)
    {
        var at = Clamp(inbound.At);
        var message = new OmniMessage
        {
            ThreadId = thread.Id,
            AccountId = account.Id,
            ChannelType = account.ChannelType,
            Direction = OmniMessageDirections.Inbound,
            ExternalMessageId = inbound.ExternalId is { Length: <= 120 } id ? id : null,
            SenderIdentifier = thread.RecipientPhoneE164 ?? thread.RecipientTelegramChatId,
            RecipientIdentifier = account.WabaPhoneNumberId ?? account.TelegramBotUsername ?? account.AlphanumericSenderId,
            Body = text,
            InteractivePayloadJson = inbound.ButtonId is null
                ? null
                : JsonSerializer.Serialize(new Dictionary<string, string?>(StringComparer.Ordinal) { ["button_id"] = inbound.ButtonId, ["button_title"] = inbound.Text }),
            DeliveryStatus = OmniDeliveryStatuses.Delivered,
            QueuedAt = at,
            SentAt = at,
            DeliveredAt = at,
        };
        await messages.AddAsync(message, cancellationToken).ConfigureAwait(false);
        thread.UnreadCount++;
        thread.LastMessageAt = at;
        thread.LastInboundAt = thread.LastInboundAt > at ? thread.LastInboundAt : at;
        thread.Status = OmniThreadStatuses.Open;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task MarkRepliedAsync(Guid threadId, CancellationToken cancellationToken)
    {
        // The customer answered: the last message that reached them becomes "replied".
        var rows = await messages.ListAsync(
            m => m.ThreadId == threadId && m.Direction == OmniMessageDirections.Outbound,
            cancellationToken).ConfigureAwait(false);
        var last = rows.Where(ReachedTheCustomer).OrderByDescending(m => m.CreatedAt).ThenByDescending(m => m.Id).FirstOrDefault();
        if (last is not null && await messages.GetByIdAsync(last.Id, cancellationToken).ConfigureAwait(false) is { } message
            && OmniDeliveryProgress.Apply(message, OmniDeliveryStatuses.Replied, clock.UtcNow))
        {
            messages.Update(message);
        }
    }

    private DateTime Clamp(DateTime? reported) => reported is { } at && at < clock.UtcNow ? at : clock.UtcNow;
}
