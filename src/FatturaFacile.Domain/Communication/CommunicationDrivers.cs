// <copyright file="CommunicationDrivers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Communication;

/// <summary>The ways a channel can deliver a message.</summary>
public static class CommunicationDrivers
{
    /// <summary>The mailer of the installation.</summary>
    public const string Mail = "mail";

    /// <summary>The mail server of the company.</summary>
    public const string Smtp = "smtp";

    /// <summary>Nothing leaves the application.</summary>
    public const string Local = "local";

    /// <summary>Twilio, for text messages and WhatsApp.</summary>
    public const string Twilio = "twilio";

    /// <summary>The Telegram bot API.</summary>
    public const string Telegram = "telegram";

    /// <summary>Gets the drivers of a channel.</summary>
    /// <param name="channel">The channel.</param>
    /// <returns>The driver names.</returns>
    public static IReadOnlyList<string> For(string channel) => channel switch
    {
        CommunicationChannelCodes.Email => [Mail, Smtp, Local],
        CommunicationChannelCodes.Telegram => [Telegram, Local],
        _ => [Twilio, Local],
    };

    /// <summary>Gets the driver of a channel the company never configured.</summary>
    /// <param name="channel">The channel.</param>
    /// <returns>The driver name.</returns>
    public static string DefaultFor(string channel) => string.Equals(channel, CommunicationChannelCodes.Email, StringComparison.Ordinal) ? Mail : Local;
}
