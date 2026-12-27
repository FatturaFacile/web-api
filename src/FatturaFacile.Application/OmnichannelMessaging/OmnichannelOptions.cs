// <copyright file="OmnichannelOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Deployment settings of the messaging providers (section "Omnichannel").</summary>
public sealed class OmnichannelOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "Omnichannel";

    /// <summary>Gets or sets the public address of the API used in callback addresses; null uses the request host.</summary>
    public Uri? PublicBaseUrl { get; set; }

    /// <summary>Gets or sets the Meta Graph address, including the API version.</summary>
    public Uri WhatsAppBaseUrl { get; set; } = new("https://graph.facebook.com/v21.0/");

    /// <summary>Gets or sets the Telegram Bot API address.</summary>
    public Uri TelegramBaseUrl { get; set; } = new("https://api.telegram.org/");

    /// <summary>Gets or sets the Twilio address.</summary>
    public Uri TwilioBaseUrl { get; set; } = new("https://api.twilio.com/");

    /// <summary>Gets or sets the Skebby address.</summary>
    public Uri SkebbyBaseUrl { get; set; } = new("https://api.skebby.it/API/v1.0/REST/");
}
