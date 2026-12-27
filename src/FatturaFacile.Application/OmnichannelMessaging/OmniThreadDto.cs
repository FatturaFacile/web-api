// <copyright file="OmniThreadDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>A conversation of the inbox.</summary>
public sealed record OmniThreadDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the contact.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the name of the contact.</summary>
    public string? ContactName { get; init; }

    /// <summary>Gets the number.</summary>
    public string? RecipientPhoneE164 { get; init; }

    /// <summary>Gets the Telegram chat.</summary>
    public string? RecipientTelegramChatId { get; init; }

    /// <summary>Gets the type of the linked record.</summary>
    public string? LinkedEntityType { get; init; }

    /// <summary>Gets the linked record.</summary>
    public Guid? LinkedEntityId { get; init; }

    /// <summary>Gets the short name of the linked record.</summary>
    public string? LinkedEntityLabel { get; init; }

    /// <summary>Gets the channel type.</summary>
    public string PreferredChannel { get; init; } = string.Empty;

    /// <summary>Gets the operator.</summary>
    public Guid? AssignedUserId { get; init; }

    /// <summary>Gets the name of the operator.</summary>
    public string? AssignedUserName { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the unread messages.</summary>
    public int UnreadCount { get; init; }

    /// <summary>Gets when the last message was exchanged.</summary>
    public DateTime? LastMessageAt { get; init; }

    /// <summary>Gets the start of the last message.</summary>
    public string? LastMessagePreview { get; init; }

    /// <summary>Gets the delivery state of the last message.</summary>
    public string? LastMessageStatus { get; init; }

    /// <summary>Gets when the conversation started.</summary>
    public DateTime? CreatedAt { get; init; }
}
