// <copyright file="TelegramMessageBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers;

/// <summary>The message of a Telegram update.</summary>
/// <param name="Text">The text.</param>
/// <param name="Chat">The chat.</param>
public sealed record TelegramMessageBody(string? Text, TelegramChatBody? Chat);
