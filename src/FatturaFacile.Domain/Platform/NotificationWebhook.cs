// <copyright file="NotificationWebhook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// An outbound webhook that receives the notifications of its owner (table "notification_webhooks").
/// </summary>
public sealed class NotificationWebhook : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member whose notifications are posted.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the https address.</summary>
    public string Url { get; set; } = string.Empty;

    /// <summary>Gets or sets the protected signing secret.</summary>
    public string ProtectedSecret { get; set; } = string.Empty;

    /// <summary>Gets or sets the subscribed events as a JSON array; "*" stands for every event.</summary>
    public string EventKeysJson { get; set; } = "[\"*\"]";

    /// <summary>Gets or sets the longest wait for an answer, in seconds.</summary>
    public int TimeoutSeconds { get; set; } = 10;

    /// <summary>Gets or sets a value indicating whether events are posted.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the status code of the last post, zero when nothing answered.</summary>
    public int? LastStatusCode { get; set; }

    /// <summary>Gets or sets the start of the last answer, or why there was none.</summary>
    public string? LastResponseBody { get; set; }

    /// <summary>Gets or sets when the last post was made.</summary>
    public DateTime? LastTriggeredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
