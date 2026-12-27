// <copyright file="UserNotification.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Platform;

/// <summary>One entry of the in-app inbox of a member in a company (table "user_notifications").</summary>
public sealed class UserNotification : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the recipient.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the kind of notification.</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Gets or sets the category, see <see cref="NotificationCatalog"/>.</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the text.</summary>
    public string? Body { get; set; }

    /// <summary>Gets or sets the frontend route or address it points to.</summary>
    public string? Url { get; set; }

    /// <summary>Gets or sets when it was read.</summary>
    public DateTime? ReadAt { get; set; }

    /// <summary>Gets or sets when it was archived; archived entries leave the inbox.</summary>
    public DateTime? ArchivedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
