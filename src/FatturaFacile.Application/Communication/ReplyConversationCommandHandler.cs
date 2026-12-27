// <copyright file="ReplyConversationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ReplyConversationCommand"/>.</summary>
/// <param name="dispatcher">The dispatcher.</param>
/// <param name="messages">The messages.</param>
/// <param name="currentUser">The signed-in user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="rules">The inbox rules.</param>
public sealed class ReplyConversationCommandHandler(CommunicationDispatcher dispatcher, IRepository<ConversationMessage> messages, ICurrentUserService currentUser, TimeProvider clock, IUnitOfWork unitOfWork, IMapper mapper, CommunicationConversations rules) : IRequestHandler<ReplyConversationCommand, ConversationMessageDto>
{
    /// <inheritdoc/>
    public Task<ConversationMessageDto> Handle(ReplyConversationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConversationMessageDto> HandleCoreAsync(ReplyConversationCommand request, CancellationToken cancellationToken)
    {
        var conversation = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (string.Equals(conversation.Status, ConversationStatuses.Closed, StringComparison.Ordinal))
        {
            throw CommunicationErrors.ConversationClosed();
        }

        if (!CommunicationRules.IsRecipient(conversation.Channel, conversation.CounterpartyAddress))
        {
            throw CommunicationErrors.InvalidRecipient();
        }

        var setting = await dispatcher.SettingAsync(conversation.Channel, cancellationToken).ConfigureAwait(false);
        var outbound = new OutboundMessage(conversation.Channel, conversation.CounterpartyAddress, conversation.Subject ?? string.Empty, request.Input.Body!)
        {
            MessageType = DeliveryMessageTypes.Conversation,
        };
        var attempt = await dispatcher.DispatchAsync(outbound, setting, cancellationToken).ConfigureAwait(false);

        // The provider call may take long: the conversation is read again so that messages received meanwhile are kept.
        unitOfWork.DiscardChanges();
        conversation = await rules.RequireAsync(request.Id, CancellationToken.None).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        ConversationMessage message = new()
        {
            ConversationId = conversation.Id,
            Direction = ConversationDirections.Outbound,
            Channel = conversation.Channel,
            SenderUserId = currentUser.UserId,
            Body = request.Input.Body!,
            DeliveryLogId = attempt.Id,
            DeliveryStatus = attempt.Status,
            OccurredAt = now,
        };
        await messages.AddAsync(message, CancellationToken.None).ConfigureAwait(false);
        if (string.Equals(conversation.Status, ConversationStatuses.Open, StringComparison.Ordinal))
        {
            conversation.Status = ConversationStatuses.Pending;
        }

        conversation.UnreadCount = 0;
        conversation.LastMessageAt = now;
        _ = await rules.SaveAsync(conversation, CancellationToken.None).ConfigureAwait(false);
        return mapper.Map<ConversationMessageDto>(message);
    }
}
