// <copyright file="TelegramLinkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The link that connects the chat of the user.</summary>
/// <param name="Url">The address to open in Telegram.</param>
public sealed record TelegramLinkDto(string Url);
