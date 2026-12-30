// <copyright file="ReplyOmniThreadCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Sends a free-form reply of an operator. Not transactional: the queued message is stored before the provider is called.</summary>
/// <param name="Id">The conversation.</param>
/// <param name="Body">The text.</param>
/// <param name="CallbackBase">The public address of the API, for delivery reports.</param>
public sealed record ReplyOmniThreadCommand(Guid Id, string? Body, Uri CallbackBase) : ICommand<OmniMessageDto>;
