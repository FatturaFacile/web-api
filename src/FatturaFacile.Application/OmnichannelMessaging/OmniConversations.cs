// <copyright file="OmniConversations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Opens a conversation or continues the open one with the same recipient.</summary>
/// <param name="threads">The conversations.</param>
/// <param name="messages">The messages.</param>
public sealed class OmniConversations(IRepository<OmniConversationThread> threads, IRepository<OmniMessage> messages)
{
    /// <summary>Gets the tracked conversation of a recipient, creating it when there is none. The change is not saved.</summary>
    /// <param name="account">The account.</param>
    /// <param name="recipient">The recipient and the record the message is about.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conversation.</returns>
    public Task<OmniConversationThread> FindOrCreateAsync(OmniMessagingAccount account, OmniRecipient recipient, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(account);
        ArgumentNullException.ThrowIfNull(recipient);
        return FindOrCreateCoreAsync(account, recipient, cancellationToken);
    }

    /// <summary>Gets the tracked conversation of an earlier message of this account.</summary>
    /// <param name="accountId">The account.</param>
    /// <param name="externalId">The identifier at the provider.</param>
    /// <param name="recipient">The sender of the answer: the conversation must be theirs.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conversation, or null.</returns>
    public Task<OmniConversationThread?> FindReferencedAsync(Guid accountId, string? externalId, OmniRecipient recipient, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(recipient);
        return FindReferencedCoreAsync(accountId, externalId, recipient, cancellationToken);
    }

    private async Task<OmniConversationThread?> FindReferencedCoreAsync(Guid accountId, string? externalId, OmniRecipient recipient, CancellationToken cancellationToken)
    {
        if (externalId is null)
        {
            return null;
        }

        var rows = await messages.ListAsync(m => m.AccountId == accountId && m.ExternalMessageId == externalId && m.Direction == OmniMessageDirections.Outbound, cancellationToken).ConfigureAwait(false);
        foreach (var threadId in rows.Select(r => r.ThreadId))
        {
            var thread = await threads.GetByIdAsync(threadId, cancellationToken).ConfigureAwait(false);
            if (thread is { IsDeleted: false }
                && string.Equals(thread.RecipientPhoneE164, recipient.Phone, StringComparison.Ordinal)
                && string.Equals(thread.RecipientTelegramChatId, recipient.ChatId, StringComparison.Ordinal))
            {
                return thread;
            }
        }

        return null;
    }

    private async Task<OmniConversationThread> FindOrCreateCoreAsync(OmniMessagingAccount account, OmniRecipient recipient, CancellationToken cancellationToken)
    {
        var (phone, chat, type, entity) = (recipient.Phone, recipient.ChatId, recipient.EntityType, recipient.EntityId);
        var rows = await threads.ListAsync(
            t => t.Status != OmniThreadStatuses.Archived && t.RecipientPhoneE164 == phone && t.RecipientTelegramChatId == chat,
            cancellationToken).ConfigureAwait(false);
        var match = rows
            .Where(t => entity is null || (string.Equals(t.LinkedEntityType, type, StringComparison.Ordinal) && t.LinkedEntityId == entity))
            .OrderByDescending(t => t.LastMessageAt)
            .ThenByDescending(t => t.Id)
            .FirstOrDefault();
        if (match is not null && await threads.GetByIdAsync(match.Id, cancellationToken).ConfigureAwait(false) is { } thread)
        {
            thread.ContactId ??= recipient.ContactId;
            thread.AccountId = account.Id;
            threads.Update(thread);
            return thread;
        }

        var created = new OmniConversationThread
        {
            ContactId = recipient.ContactId,
            AccountId = account.Id,
            RecipientPhoneE164 = phone,
            RecipientTelegramChatId = chat,
            LinkedEntityType = type,
            LinkedEntityId = entity,
            PreferredChannel = account.ChannelType,
        };
        await threads.AddAsync(created, cancellationToken).ConfigureAwait(false);
        return created;
    }
}
