// <copyright file="SelfBillingEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>One entry of the history of an agreement or of a run.</summary>
public sealed class SelfBillingEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets AGREEMENT or RUN.</summary>
    public string SubjectType { get; set; } = string.Empty;

    /// <summary>Gets or sets the record.</summary>
    public Guid SubjectId { get; set; }

    /// <summary>Gets or sets what happened.</summary>
    public string Action { get; set; } = string.Empty;

    /// <summary>Gets or sets the status before.</summary>
    public string? FromStatus { get; set; }

    /// <summary>Gets or sets the status after.</summary>
    public string? ToStatus { get; set; }

    /// <summary>Gets or sets who did it.</summary>
    public Guid? ActorId { get; set; }

    /// <summary>Gets or sets USER, SUPPLIER or SYSTEM.</summary>
    public string ActorType { get; set; } = string.Empty;

    /// <summary>Gets or sets ids, numbers and counts, as JSON.</summary>
    public string? Payload { get; set; }

    /// <summary>Assigns the company.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
