// <copyright file="ContactChannelPreference.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Communication;

/// <summary>Whether a contact opted out of one channel (table "comm_contact_preferences"). It narrows consent, never widens it.</summary>
public sealed class ContactChannelPreference : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the contact.</summary>
    public Guid ContactId { get; set; }

    /// <summary>Gets or sets the channel.</summary>
    public string Channel { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the contact opted out.</summary>
    public bool IsOptedOut { get; set; }

    /// <summary>Gets or sets why.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets when it changed.</summary>
    public DateTime? ChangedAt { get; set; }

    /// <summary>Gets or sets who changed it.</summary>
    public Guid? ChangedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
