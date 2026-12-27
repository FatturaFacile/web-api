// <copyright file="AssignConversationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Assigns a conversation to a member, or to nobody.</summary>
/// <param name="Id">The conversation.</param>
/// <param name="Input">The member.</param>
public sealed record AssignConversationCommand(Guid Id, AssignConversationInput Input) : IRequest<ConversationDto>;
