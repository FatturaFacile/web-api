// <copyright file="OmniMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>One message of a conversation with its delivery receipts (table "omni_message_delivery_logs").</summary>
public sealed class OmniMessage : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the conversation.</summary>
    public Guid ThreadId { get; set; }

    /// <summary>Gets or sets the channel account.</summary>
    public Guid? AccountId { get; set; }

    /// <summary>Gets or sets the template.</summary>
    public Guid? TemplateId { get; set; }

    /// <summary>Gets or sets the channel type.</summary>
    public string ChannelType { get; set; } = string.Empty;

    /// <summary>Gets or sets the direction.</summary>
    public string Direction { get; set; } = string.Empty;

    /// <summary>Gets or sets the identifier at the provider.</summary>
    public string? ExternalMessageId { get; set; }

    /// <summary>Gets or sets the sender.</summary>
    public string? SenderIdentifier { get; set; }

    /// <summary>Gets or sets the recipient.</summary>
    public string? RecipientIdentifier { get; set; }

    /// <summary>Gets or sets the text.</summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>Gets or sets the type of the attached document.</summary>
    public string? AttachmentDocumentType { get; set; }

    /// <summary>Gets or sets the storage path of the attachment.</summary>
    public string? AttachmentStoragePath { get; set; }

    /// <summary>Gets or sets the payment link.</summary>
    public string? PaymentLinkUrl { get; set; }

    /// <summary>Gets or sets the message category.</summary>
    public string? Category { get; set; }

    /// <summary>Gets or sets the interactive payload as JSON.</summary>
    public string? InteractivePayloadJson { get; set; }

    /// <summary>Gets or sets the delivery state.</summary>
    public string DeliveryStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets why it failed.</summary>
    public string? FailureReason { get; set; }

    /// <summary>Gets or sets a value indicating whether it replaces another message.</summary>
    public bool IsFallbackAttempt { get; set; }

    /// <summary>Gets or sets a value indicating whether it is an internal audit line.</summary>
    public bool IsSystem { get; set; }

    /// <summary>Gets or sets the replaced message.</summary>
    public Guid? ParentMessageId { get; set; }

    /// <summary>Gets or sets the credits spent.</summary>
    public decimal CostCreditsUsed { get; set; }

    /// <summary>Gets or sets when it was queued.</summary>
    public DateTime? QueuedAt { get; set; }

    /// <summary>Gets or sets when it was sent.</summary>
    public DateTime? SentAt { get; set; }

    /// <summary>Gets or sets when it was delivered.</summary>
    public DateTime? DeliveredAt { get; set; }

    /// <summary>Gets or sets when it was read.</summary>
    public DateTime? ReadAt { get; set; }

    /// <summary>Gets or sets when it was answered.</summary>
    public DateTime? RepliedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
