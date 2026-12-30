// <copyright file="OmniCredentialKeys.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The names of the provider credentials.</summary>
public static class OmniCredentialKeys
{
    /// <summary>WhatsApp and Skebby access token.</summary>
    public const string AccessToken = "access_token";

    /// <summary>Telegram bot token.</summary>
    public const string BotToken = "bot_token";

    /// <summary>Swisscom client identifier.</summary>
    public const string ApiKey = "api_key";

    /// <summary>Swisscom secret.</summary>
    public const string ApiSecret = "api_secret";

    /// <summary>Twilio account.</summary>
    public const string AccountSid = "account_sid";

    /// <summary>Twilio token.</summary>
    public const string AuthToken = "auth_token";

    /// <summary>Skebby user key.</summary>
    public const string UserKey = "user_key";

    /// <summary>SMS numeric sender.</summary>
    public const string NumericSender = "numeric_sender";

    /// <summary>Twilio messaging service.</summary>
    public const string MessagingServiceSid = "messaging_service_sid";

    /// <summary>WhatsApp webhook verification token, sent as its own member.</summary>
    public const string VerifyToken = "verify_token";

    /// <summary>Gets the names accepted inside "credentials".</summary>
    public static IReadOnlyList<string> All { get; } =
        [AccessToken, BotToken, ApiKey, ApiSecret, AccountSid, AuthToken, UserKey, NumericSender, MessagingServiceSid];
}
