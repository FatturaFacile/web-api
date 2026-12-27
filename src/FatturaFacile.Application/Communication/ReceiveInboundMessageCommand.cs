// <copyright file="ReceiveInboundMessageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Records a message received on a channel.</summary>
/// <param name="Input">The message.</param>
public sealed record ReceiveInboundMessageCommand(InboundMessageInput Input) : IRequest<ConversationMessageDto>;
