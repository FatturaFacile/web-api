// <copyright file="CommunicationCredentials.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;

namespace FatturaFacile.Application.Communication;

/// <summary>The credential keys the drivers understand.</summary>
public static class CommunicationCredentials
{
    /// <summary>The mail server.</summary>
    public const string Host = "host";

    /// <summary>The mail server port.</summary>
    public const string Port = "port";

    /// <summary>The transport security: tls or none.</summary>
    public const string Encryption = "encryption";

    /// <summary>The mail server user.</summary>
    public const string Username = "username";

    /// <summary>The mail server password.</summary>
    public const string Password = "password";

    /// <summary>The sender address.</summary>
    public const string FromAddress = "from_address";

    /// <summary>The sender name.</summary>
    public const string FromName = "from_name";

    /// <summary>The Twilio account.</summary>
    public const string AccountSid = "account_sid";

    /// <summary>The Twilio token.</summary>
    public const string AuthToken = "auth_token";

    /// <summary>The Twilio sender.</summary>
    public const string From = "from";

    /// <summary>The Telegram bot token.</summary>
    public const string BotToken = "bot_token";

    /// <summary>The signing secret of inbound e-mail.</summary>
    public const string InboundSecret = "inbound_secret";

    /// <summary>Gets the keys never shown once stored.</summary>
    public static IReadOnlyList<string> Secrets { get; } = [Password, AuthToken, BotToken, InboundSecret];

    /// <summary>Gets the keys of a driver.</summary>
    /// <param name="driver">The driver.</param>
    /// <returns>The keys.</returns>
    public static IReadOnlyList<string> For(string driver) => driver switch
    {
        CommunicationDrivers.Smtp => [Host, Port, Encryption, Username, Password, FromAddress, FromName, InboundSecret],
        CommunicationDrivers.Twilio => [AccountSid, AuthToken, From],
        CommunicationDrivers.Telegram => [BotToken],
        CommunicationDrivers.Mail or CommunicationDrivers.Local => [InboundSecret],
        _ => [],
    };
}
