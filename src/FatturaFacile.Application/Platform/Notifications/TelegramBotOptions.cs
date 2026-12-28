// <copyright file="TelegramBotOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>The Telegram bot of the installation; without a user name linking is unavailable.</summary>
public sealed class TelegramBotOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "PlatformNotifications:Telegram";

    /// <summary>Gets or sets the user name of the bot, without "@".</summary>
    public string? BotUsername { get; set; }

    /// <summary>Gets or sets the secret part of the webhook address.</summary>
    public string? WebhookSecret { get; set; }

    /// <summary>Gets or sets the token of the bot, used to send; without it Telegram messages fail.</summary>
    public string? BotToken { get; set; }
}
