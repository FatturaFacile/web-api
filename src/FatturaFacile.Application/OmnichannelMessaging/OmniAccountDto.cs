// <copyright file="OmniAccountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>An account without its secrets.</summary>
[SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "Returned as text.")]
public sealed record OmniAccountDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the channel type.</summary>
    public string ChannelType { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string DisplayName { get; init; } = string.Empty;

    /// <summary>Gets the WhatsApp phone number identifier.</summary>
    public string? WabaPhoneNumberId { get; init; }

    /// <summary>Gets the WhatsApp business account identifier.</summary>
    public string? WabaBusinessAccountId { get; init; }

    /// <summary>Gets the Telegram bot user name.</summary>
    public string? TelegramBotUsername { get; init; }

    /// <summary>Gets the SMS alphanumeric sender.</summary>
    public string? AlphanumericSenderId { get; init; }

    /// <summary>Gets the AGCOM alias registration code.</summary>
    public string? AgcomAliasRegistrationCode { get; init; }

    /// <summary>Gets the opt-out keywords in force.</summary>
    public IReadOnlyList<string> OptOutKeywords { get; init; } = [];

    /// <summary>Gets the fallback delay.</summary>
    public int FallbackDelayMinutes { get; init; }

    /// <summary>Gets a value indicating whether the account is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets a value indicating whether the account is the default of its family.</summary>
    public bool IsDefaultForChannel { get; init; }

    /// <summary>Gets a value indicating whether credentials are stored.</summary>
    public bool HasCredentials { get; init; }

    /// <summary>Gets the address the provider calls; filled by the host.</summary>
    public string? WebhookUrl { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }
}
