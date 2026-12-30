// <copyright file="IntercompanySyncEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Intercompany;

/// <summary>
/// One entry of the log of a transaction link.
/// </summary>
public sealed class IntercompanySyncEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant that owns the group.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the consolidation group.</summary>
    public Guid GroupId { get; set; }

    /// <summary>Gets or sets the transaction link.</summary>
    public Guid TransactionId { get; set; }

    /// <summary>Gets or sets the event code.</summary>
    public string Event { get; set; } = string.Empty;

    /// <summary>Gets or sets the translation key of the message.</summary>
    public string? MessageKey { get; set; }

    /// <summary>Gets or sets the details, as a JSON object.</summary>
    public string Context { get; set; } = "{}";

    /// <summary>Gets or sets the amount concerned.</summary>
    public decimal? Amount { get; set; }

    /// <summary>Gets or sets when it happened.</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>Gets or sets who did it.</summary>
    public Guid? UserId { get; set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
