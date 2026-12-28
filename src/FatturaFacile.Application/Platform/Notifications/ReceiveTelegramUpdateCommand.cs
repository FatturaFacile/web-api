// <copyright file="ReceiveTelegramUpdateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>An update sent by the Telegram bot.</summary>
/// <param name="Secret">The secret of the address.</param>
/// <param name="Text">The message text.</param>
/// <param name="ChatId">The chat.</param>
public sealed record ReceiveTelegramUpdateCommand(string Secret, string? Text, string? ChatId) : IRequest<Unit>;
