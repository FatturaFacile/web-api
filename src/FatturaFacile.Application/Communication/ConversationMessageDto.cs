// <copyright file="ConversationMessageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A message of a conversation.</summary>
public sealed class ConversationMessageDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the conversation.</summary>
    public Guid ConversationId { get; init; }

    /// <summary>Gets the direction.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets the address of the counterparty who wrote.</summary>
    public string? SenderAddress { get; init; }

    /// <summary>Gets the member who wrote.</summary>
    public Guid? SenderUserId { get; init; }

    /// <summary>Gets the text.</summary>
    public string Body { get; init; } = string.Empty;

    /// <summary>Gets the delivery log entry.</summary>
    public Guid? DeliveryLogId { get; init; }

    /// <summary>Gets the outcome of the delivery.</summary>
    public string? DeliveryStatus { get; init; }

    /// <summary>Gets when it was received or sent.</summary>
    public DateTime OccurredAt { get; init; }
}
