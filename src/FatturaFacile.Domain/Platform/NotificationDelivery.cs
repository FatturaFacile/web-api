// <copyright file="NotificationDelivery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>One attempt to reach a member on a channel outside the inbox (table "notification_deliveries").</summary>
public sealed class NotificationDelivery : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the recipient.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the inbox entry it belongs to.</summary>
    public Guid? NotificationId { get; set; }

    /// <summary>Gets or sets the webhook of a delivery on the webhook channel.</summary>
    public Guid? WebhookId { get; set; }

    /// <summary>Gets or sets the event.</summary>
    public string EventKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the category.</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Gets or sets the channel.</summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the short text, used when the message is sent later.</summary>
    public string? Body { get; set; }

    /// <summary>Gets or sets the frontend route it points to.</summary>
    public string? Url { get; set; }

    /// <summary>Gets or sets the state, see <see cref="NotificationDeliveryStatuses"/>.</summary>
    public string Status { get; set; } = NotificationDeliveryStatuses.Queued;

    /// <summary>Gets or sets a value indicating whether it waits for a digest.</summary>
    public bool Digest { get; set; }

    /// <summary>Gets or sets when a queued delivery may leave.</summary>
    public DateTime? DueAt { get; set; }

    /// <summary>Gets or sets the number of attempts.</summary>
    public int AttemptCount { get; set; }

    /// <summary>Gets or sets the last error.</summary>
    public string? Error { get; set; }

    /// <summary>Gets or sets the reference of the provider.</summary>
    public string? ProviderReference { get; set; }

    /// <summary>Gets or sets when the provider accepted it.</summary>
    public DateTime? SentAt { get; set; }

    /// <summary>Gets or sets when the notification was read.</summary>
    public DateTime? OpenedAt { get; set; }

    /// <summary>Gets or sets when the last attempt failed.</summary>
    public DateTime? FailedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
