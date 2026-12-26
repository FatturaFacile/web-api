// <copyright file="DeliveryChannel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>The transports of a report delivery.</summary>
public static class DeliveryChannel
{
    /// <summary>E-mail with a signed link.</summary>
    public const string Email = "email";

    /// <summary>Telegram.</summary>
    public const string Telegram = "telegram";

    /// <summary>A signed webhook.</summary>
    public const string Webhook = "webhook";

    /// <summary>SFTP upload.</summary>
    public const string Sftp = "sftp";

    /// <summary>The documents module.</summary>
    public const string Documents = "documents";
}
