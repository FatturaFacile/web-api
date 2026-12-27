// <copyright file="CommunicationConversation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Communication;

/// <summary>
/// A thread with one counterparty on one channel in the inbox (table "comm_conversations"). Messages of the same
/// counterparty and channel are gathered here while the conversation is not closed.
/// </summary>
public sealed class CommunicationConversation : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the version that stops concurrent changes from losing each other.</summary>
    public int LockVersion { get; }

    /// <summary>Gets or sets the channel.</summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>Gets or sets the address of the counterparty, in lower case.</summary>
    public string CounterpartyAddress { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the counterparty.</summary>
    public string? CounterpartyName { get; set; }

    /// <summary>Gets or sets the contact found by the address.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the subject.</summary>
    public string? Subject { get; set; }

    /// <summary>Gets or sets the state.</summary>
    public string Status { get; set; } = ConversationStatuses.Open;

    /// <summary>Gets or sets the member who handles it.</summary>
    public Guid? AssignedTo { get; set; }

    /// <summary>Gets or sets when it was assigned.</summary>
    public DateTime? AssignedAt { get; set; }

    /// <summary>Gets or sets the number of unread messages.</summary>
    public int UnreadCount { get; set; }

    /// <summary>Gets or sets the time of the latest message.</summary>
    public DateTime? LastMessageAt { get; set; }

    /// <summary>Gets or sets when it was resolved or closed.</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
