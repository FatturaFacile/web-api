// <copyright file="CommunicationConversations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Communication;

/// <summary>The rules of the inbox: messages of one channel and counterparty gather in one conversation until it is closed.</summary>
/// <param name="conversations">The conversations.</param>
/// <param name="messages">The messages.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CommunicationConversations(
    IRepository<CommunicationConversation> conversations,
    IRepository<ConversationMessage> messages,
    IRepository<Contact> contacts,
    TimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
{
    /// <summary>Gets a tracked conversation.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conversation.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The conversation does not exist.</exception>
    public async Task<CommunicationConversation> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var row = await conversations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return row is { IsDeleted: false } ? row : throw CommunicationErrors.ConversationNotFound();
    }

    /// <summary>Records a received message and saves it. It opens a conversation again when it was pending or resolved.</summary>
    /// <param name="input">The validated message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored message.</returns>
    public Task<ConversationMessageDto> ReceiveAsync(InboundMessageInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return ReceiveCoreAsync(input, cancellationToken);
    }

    /// <summary>Saves a changed conversation and shows it.</summary>
    /// <param name="conversation">The tracked conversation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The representation.</returns>
    public async Task<ConversationDto> SaveAsync(CommunicationConversation conversation, CancellationToken cancellationToken)
    {
        conversations.Update(conversation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Present(conversation);
    }

    /// <summary>Shows a conversation without its messages.</summary>
    /// <param name="conversation">The conversation.</param>
    /// <returns>The representation.</returns>
    public ConversationDto Present(CommunicationConversation conversation) => mapper.Map<ConversationDto>(conversation);

    private async Task<ConversationMessageDto> ReceiveCoreAsync(InboundMessageInput input, CancellationToken cancellationToken)
    {
        var channel = input.Channel!;
        var address = input.Address!.Trim().ToLowerInvariant();
        var when = input.ReceivedAt?.UtcDateTime ?? clock.GetUtcNow().UtcDateTime;
        var found = await conversations.ListAsync(
            c => c.Channel == channel && c.CounterpartyAddress == address && c.Status != ConversationStatuses.Closed && c.DeletedAt == null,
            cancellationToken).ConfigureAwait(false);
        var latest = found.OrderByDescending(c => c.LastMessageAt).ThenByDescending(c => c.Id).FirstOrDefault();
        var conversation = latest is null ? null : await conversations.GetByIdAsync(latest.Id, cancellationToken).ConfigureAwait(false);
        if (conversation is null)
        {
            conversation = new CommunicationConversation
            {
                Channel = channel,
                CounterpartyAddress = address,
                CounterpartyName = input.Name,
                ContactId = await ContactAsync(channel, address, cancellationToken).ConfigureAwait(false),
                Subject = input.Subject,
                LastMessageAt = when,
                UnreadCount = 1,
            };
            await conversations.AddAsync(conversation, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            if (string.Equals(conversation.Status, ConversationStatuses.Pending, StringComparison.Ordinal)
                || string.Equals(conversation.Status, ConversationStatuses.Resolved, StringComparison.Ordinal))
            {
                conversation.Status = ConversationStatuses.Open;
            }

            conversation.ResolvedAt = null;
            conversation.UnreadCount++;

            // A message delivered late does not move the conversation back in the list.
            conversation.LastMessageAt = conversation.LastMessageAt > when ? conversation.LastMessageAt : when;
            conversations.Update(conversation);
        }

        ConversationMessage message = new()
        {
            ConversationId = conversation.Id,
            Direction = ConversationDirections.Inbound,
            Channel = channel,
            SenderAddress = address,
            Body = input.Body!,
            OccurredAt = when,
        };
        await messages.AddAsync(message, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ConversationMessageDto>(message);
    }

    private async Task<Guid?> ContactAsync(string channel, string address, CancellationToken cancellationToken)
    {
        var found = string.Equals(channel, CommunicationChannelCodes.Email, StringComparison.Ordinal)
#pragma warning disable CA1304, CA1311, CA1862, MA0011 // Translated to SQL LOWER by the provider.
            ? await contacts.ListAsync(c => c.Email != null && c.Email.ToLower() == address && c.DeletedAt == null, cancellationToken).ConfigureAwait(false)
#pragma warning restore CA1304, CA1311, CA1862, MA0011
            : await contacts.ListAsync(c => c.Phone == address && c.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : found.OrderBy(c => c.Id).First().Id;
    }
}
