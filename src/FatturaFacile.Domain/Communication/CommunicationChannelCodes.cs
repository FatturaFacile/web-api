// <copyright file="CommunicationChannelCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Communication;

/// <summary>The channels a message can leave on.</summary>
public static class CommunicationChannelCodes
{
    /// <summary>E-mail.</summary>
    public const string Email = "email";

    /// <summary>WhatsApp.</summary>
    public const string WhatsApp = "whatsapp";

    /// <summary>Telegram.</summary>
    public const string Telegram = "telegram";

    /// <summary>Text message.</summary>
    public const string Sms = "sms";

    /// <summary>Gets every channel.</summary>
    public static IReadOnlyList<string> All { get; } = [Email, WhatsApp, Telegram, Sms];
}
