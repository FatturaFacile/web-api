// <copyright file="ReceiveInboundMessageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ReceiveInboundMessageCommand"/>.</summary>
/// <param name="rules">The inbox rules.</param>
public sealed class ReceiveInboundMessageCommandHandler(CommunicationConversations rules) : IRequestHandler<ReceiveInboundMessageCommand, ConversationMessageDto>
{
    /// <inheritdoc/>
    public Task<ConversationMessageDto> Handle(ReceiveInboundMessageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return rules.ReceiveAsync(request.Input, cancellationToken);
    }
}
