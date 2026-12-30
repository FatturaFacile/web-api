// <copyright file="ConversationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A conversation of the inbox.</summary>
public sealed class ConversationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets the address of the counterparty.</summary>
    public string CounterpartyAddress { get; init; } = string.Empty;

    /// <summary>Gets the name of the counterparty.</summary>
    public string? CounterpartyName { get; init; }

    /// <summary>Gets the contact.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the subject.</summary>
    public string? Subject { get; init; }

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the member who handles it.</summary>
    public Guid? AssignedTo { get; init; }

    /// <summary>Gets when it was assigned.</summary>
    public DateTime? AssignedAt { get; init; }

    /// <summary>Gets the number of unread messages.</summary>
    public int UnreadCount { get; init; }

    /// <summary>Gets the time of the latest message.</summary>
    public DateTime? LastMessageAt { get; init; }

    /// <summary>Gets when it was resolved or closed.</summary>
    public DateTime? ResolvedAt { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets or sets the messages, oldest first; only when one conversation is read.</summary>
    public IReadOnlyList<ConversationMessageDto>? Messages { get; set; }
}
