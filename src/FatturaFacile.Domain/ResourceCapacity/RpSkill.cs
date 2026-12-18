// <copyright file="RpSkill.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ResourceCapacity;

/// <summary>A skill of the planning taxonomy.</summary>
public sealed class RpSkill : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the category.</summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>Gets or sets the name, unique in its category.</summary>
    public string SkillName { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether a safety certificate is needed to use the skill.</summary>
    public bool RequiresCertification { get; set; }

    /// <summary>Gets or sets the code of the required certificate.</summary>
    public string? CertificationCode { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
