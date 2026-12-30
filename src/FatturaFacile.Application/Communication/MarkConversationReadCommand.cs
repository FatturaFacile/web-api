// <copyright file="MarkConversationReadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Marks the messages of a conversation as read.</summary>
/// <param name="Id">The conversation.</param>
public sealed record MarkConversationReadCommand(Guid Id) : IRequest<ConversationDto>;
