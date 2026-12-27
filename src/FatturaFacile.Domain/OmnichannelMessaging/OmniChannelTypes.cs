// <copyright file="OmniChannelTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>The channel types and their families.</summary>
public static class OmniChannelTypes
{
    /// <summary>WhatsApp through the Meta Cloud API.</summary>
    public const string WhatsApp = "whatsapp_cloud_api_meta";

    /// <summary>A Telegram bot.</summary>
    public const string Telegram = "telegram_bot";

    /// <summary>SMS through Swisscom.</summary>
    public const string SmsSwisscom = "sms_swisscom";

    /// <summary>SMS through Skebby.</summary>
    public const string SmsSkebby = "sms_skebby";

    /// <summary>SMS through Twilio.</summary>
    public const string SmsTwilio = "sms_twilio";

    /// <summary>Gets every channel type.</summary>
    public static IReadOnlyList<string> All { get; } = [WhatsApp, Telegram, SmsSwisscom, SmsSkebby, SmsTwilio];

    /// <summary>The family of a channel type: the SMS providers share one.</summary>
    /// <param name="channelType">The channel type.</param>
    /// <returns>"whatsapp", "telegram" or "sms".</returns>
    public static string Family(string channelType) => channelType switch
    {
        WhatsApp => "whatsapp",
        Telegram => "telegram",
        _ => "sms",
    };
}
