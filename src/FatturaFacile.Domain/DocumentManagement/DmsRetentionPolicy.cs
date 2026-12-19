// <copyright file="DmsRetentionPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>How long documents of a type are kept and what happens afterwards.</summary>
public sealed class DmsRetentionPolicy : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the type of document the policy covers; empty covers every type.</summary>
    public string? DocumentType { get; set; }

    /// <summary>Gets or sets how many months the documents are kept.</summary>
    public int RetentionMonths { get; set; }

    /// <summary>Gets or sets what happens when the time is over, one of <see cref="DmsRetentionActions"/>.</summary>
    public string Action { get; set; } = DmsRetentionActions.Archive;

    /// <summary>Gets or sets a value indicating whether the policy is in force.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
