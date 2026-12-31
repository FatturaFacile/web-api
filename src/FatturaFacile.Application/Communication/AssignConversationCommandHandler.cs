// <copyright file="AssignConversationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.OmnichannelMessaging;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="AssignConversationCommand"/>.</summary>
/// <param name="operators">The members of the company.</param>
/// <param name="clock">The clock.</param>
/// <param name="rules">The inbox rules.</param>
public sealed class AssignConversationCommandHandler(OmniOperators operators, TimeProvider clock, CommunicationConversations rules) : IRequestHandler<AssignConversationCommand, ConversationDto>
{
    /// <inheritdoc/>
    public Task<ConversationDto> Handle(AssignConversationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConversationDto> HandleCoreAsync(AssignConversationCommand request, CancellationToken cancellationToken)
    {
        var conversation = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var userId = request.Input.UserId;
        if (userId is not null && !(await operators.ListAsync(cancellationToken).ConfigureAwait(false)).Any(o => o.Id == userId))
        {
            throw CommunicationErrors.UnknownAssignee();
        }

        conversation.AssignedTo = userId;
        conversation.AssignedAt = userId is null ? null : clock.GetUtcNow().UtcDateTime;
        return await rules.SaveAsync(conversation, cancellationToken).ConfigureAwait(false);
    }
}
