// <copyright file="ConversationMessage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Communication;

/// <summary>One received or sent message of a conversation (table "comm_conversation_messages").</summary>
public sealed class ConversationMessage : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the conversation.</summary>
    public Guid ConversationId { get; set; }

    /// <summary>Gets or sets the direction.</summary>
    public string Direction { get; set; } = ConversationDirections.Inbound;

    /// <summary>Gets or sets the channel.</summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>Gets or sets the address of the counterparty who wrote.</summary>
    public string? SenderAddress { get; set; }

    /// <summary>Gets or sets the member who wrote.</summary>
    public Guid? SenderUserId { get; set; }

    /// <summary>Gets or sets the text.</summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>Gets or sets the delivery log entry of a sent message.</summary>
    public Guid? DeliveryLogId { get; set; }

    /// <summary>Gets or sets the outcome of the delivery of a sent message.</summary>
    public string? DeliveryStatus { get; set; }

    /// <summary>Gets or sets when it was received or sent.</summary>
    public DateTime OccurredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
