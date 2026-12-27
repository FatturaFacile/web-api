// <copyright file="CommunicationOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>The settings of the outbound providers (section "Communication").</summary>
public sealed class CommunicationOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "Communication";

    /// <summary>Gets or sets the address of Twilio.</summary>
    public Uri TwilioBaseUrl { get; set; } = new("https://api.twilio.com/");

    /// <summary>Gets or sets the address of the Telegram bot API.</summary>
    public Uri TelegramBaseUrl { get; set; } = new("https://api.telegram.org/");
}
