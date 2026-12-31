// <copyright file="GetConversationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Handles <see cref="GetConversationQuery"/>.</summary>
/// <param name="messages">The messages.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="rules">The inbox rules.</param>
public sealed class GetConversationQueryHandler(IRepository<ConversationMessage> messages, IMapper mapper, CommunicationConversations rules) : IRequestHandler<GetConversationQuery, ConversationDto>
{
    /// <inheritdoc/>
    public Task<ConversationDto> Handle(GetConversationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ConversationDto> HandleCoreAsync(GetConversationQuery request, CancellationToken cancellationToken)
    {
        var conversation = await rules.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var found = await messages.ListAsync(m => m.ConversationId == request.Id && m.DeletedAt == null, cancellationToken).ConfigureAwait(false);
        var result = rules.Present(conversation);
        result.Messages = [.. found.OrderBy(m => m.OccurredAt).ThenBy(m => m.Id).Select(mapper.Map<ConversationMessageDto>)];
        return result;
    }
}
