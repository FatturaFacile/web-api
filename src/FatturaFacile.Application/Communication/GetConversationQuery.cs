// <copyright file="GetConversationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Shows a conversation with its messages.</summary>
/// <param name="Id">The conversation.</param>
public sealed record GetConversationQuery(Guid Id) : IRequest<ConversationDto>;
