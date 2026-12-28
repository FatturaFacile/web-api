// <copyright file="ReplyConversationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Answers a conversation on its channel.</summary>
/// <param name="Id">The conversation.</param>
/// <param name="Input">The answer.</param>
public sealed record ReplyConversationCommand(Guid Id, ReplyConversationInput Input) : IRequest<ConversationMessageDto>;
