// <copyright file="OmniMessageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>A message of a conversation.</summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1056:URI-like properties should not be strings", Justification = "Returned as text.")]
public sealed record OmniMessageDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the conversation.</summary>
    public Guid ThreadId { get; init; }

    /// <summary>Gets the account.</summary>
    public Guid? AccountId { get; init; }

    /// <summary>Gets the template.</summary>
    public Guid? TemplateId { get; init; }

    /// <summary>Gets the channel type.</summary>
    public string ChannelType { get; init; } = string.Empty;

    /// <summary>Gets the direction.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the identifier at the provider.</summary>
    public string? ExternalMessageId { get; init; }

    /// <summary>Gets the sender.</summary>
    public string? SenderIdentifier { get; init; }

    /// <summary>Gets the recipient.</summary>
    public string? RecipientIdentifier { get; init; }

    /// <summary>Gets the text.</summary>
    public string MessageBody { get; init; } = string.Empty;

    /// <summary>Gets the type of the attachment.</summary>
    public string? AttachmentDocumentType { get; init; }

    /// <summary>Gets or initializes a value indicating whether a document is attached.</summary>
    public bool HasAttachment { get; init; }

    /// <summary>Gets the payment link.</summary>
    public string? PaymentLinkUrl { get; init; }

    /// <summary>Gets the interactive payload.</summary>
    public System.Text.Json.JsonElement? InteractivePayload { get; init; }

    /// <summary>Gets the delivery state.</summary>
    public string DeliveryStatus { get; init; } = string.Empty;

    /// <summary>Gets why it failed.</summary>
    public string? FailureReason { get; init; }

    /// <summary>Gets or initializes a value indicating whether it replaces another message.</summary>
    public bool IsFallbackAttempt { get; init; }

    /// <summary>Gets or initializes a value indicating whether it is an audit line.</summary>
    public bool IsSystem { get; init; }

    /// <summary>Gets the replaced message.</summary>
    public Guid? ParentMessageId { get; init; }

    /// <summary>Gets the credits spent.</summary>
    public decimal CostCreditsUsed { get; init; }

    /// <summary>Gets when it was queued.</summary>
    public DateTime? QueuedAt { get; init; }

    /// <summary>Gets when it was sent.</summary>
    public DateTime? SentAt { get; init; }

    /// <summary>Gets when it was delivered.</summary>
    public DateTime? DeliveredAt { get; init; }

    /// <summary>Gets when it was read.</summary>
    public DateTime? ReadAt { get; init; }

    /// <summary>Gets when it was answered.</summary>
    public DateTime? RepliedAt { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
