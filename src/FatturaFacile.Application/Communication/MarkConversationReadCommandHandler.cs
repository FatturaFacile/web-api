// <copyright file="MarkConversationReadCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="MarkConversationReadCommand"/>.</summary>
/// <param name="rules">The inbox rules.</param>
public sealed class MarkConversationReadCommandHandler(CommunicationConversations rules) : IRequestHandler<MarkConversationReadCommand, ConversationDto>
{
    /// <inheritdoc/>
    public Task<ConversationDto> Handle(MarkConversationReadCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConversationDto> HandleCoreAsync(MarkConversationReadCommand request, CancellationToken cancellationToken)
    {
        var conversation = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        conversation.UnreadCount = 0;
        return await rules.SaveAsync(conversation, cancellationToken).ConfigureAwait(false);
    }
}
