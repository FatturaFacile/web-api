// <copyright file="TelegramChatBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers;

/// <summary>The chat of a Telegram message.</summary>
/// <param name="Id">The chat identifier.</param>
public sealed record TelegramChatBody(long? Id);
