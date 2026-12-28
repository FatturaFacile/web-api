// <copyright file="OmniConversationThread.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>One conversation with a customer on a phone number or Telegram chat (table "omni_conversation_threads").</summary>
public sealed class OmniConversationThread : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the contact.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the channel account.</summary>
    public Guid? AccountId { get; set; }

    /// <summary>Gets or sets the phone number in E.164 form.</summary>
    public string? RecipientPhoneE164 { get; set; }

    /// <summary>Gets or sets the Telegram chat.</summary>
    public string? RecipientTelegramChatId { get; set; }

    /// <summary>Gets or sets the type of the linked record, one of <see cref="OmniLinkedEntityTypes"/>.</summary>
    public string? LinkedEntityType { get; set; }

    /// <summary>Gets or sets the linked record.</summary>
    public Guid? LinkedEntityId { get; set; }

    /// <summary>Gets or sets the channel type of the last message.</summary>
    public string PreferredChannel { get; set; } = string.Empty;

    /// <summary>Gets or sets the operator in charge.</summary>
    public Guid? AssignedUserId { get; set; }

    /// <summary>Gets or sets the state, one of <see cref="OmniThreadStatuses"/>.</summary>
    public string Status { get; set; } = OmniThreadStatuses.Open;

    /// <summary>Gets or sets the number of unread customer messages.</summary>
    public int UnreadCount { get; set; }

    /// <summary>Gets or sets when the last message was exchanged.</summary>
    public DateTime? LastMessageAt { get; set; }

    /// <summary>Gets or sets when the customer last wrote; opens the WhatsApp service window.</summary>
    public DateTime? LastInboundAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
