// <copyright file="EvaluateOmniFallbackCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Sends the SMS fallback of a message of the active company when it is still needed.</summary>
/// <param name="MessageId">The message.</param>
public sealed record EvaluateOmniFallbackCommand(Guid MessageId) : IRequest<bool>;
