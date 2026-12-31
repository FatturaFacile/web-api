// <copyright file="ChangeConversationStatusCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="ChangeConversationStatusCommand"/>.</summary>
/// <param name="clock">The clock.</param>
/// <param name="rules">The inbox rules.</param>
public sealed class ChangeConversationStatusCommandHandler(TimeProvider clock, CommunicationConversations rules) : IRequestHandler<ChangeConversationStatusCommand, ConversationDto>
{
    /// <inheritdoc/>
    public Task<ConversationDto> Handle(ChangeConversationStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConversationDto> HandleCoreAsync(ChangeConversationStatusCommand request, CancellationToken cancellationToken)
    {
        var conversation = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var status = request.Input.Status!;
        conversation.Status = status;
        var ended = string.Equals(status, ConversationStatuses.Resolved, StringComparison.Ordinal)
            || string.Equals(status, ConversationStatuses.Closed, StringComparison.Ordinal);
        conversation.ResolvedAt = ended ? clock.GetUtcNow().UtcDateTime : null;
        return await rules.SaveAsync(conversation, cancellationToken).ConfigureAwait(false);
    }
}
