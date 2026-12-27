// <copyright file="ChangeConversationStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Moves a conversation to another state.</summary>
/// <param name="Id">The conversation.</param>
/// <param name="Input">The state.</param>
public sealed record ChangeConversationStatusCommand(Guid Id, ConversationStatusInput Input) : IRequest<ConversationDto>;
