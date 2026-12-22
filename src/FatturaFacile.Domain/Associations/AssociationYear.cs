// <copyright file="AssociationYear.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Associative or sporting year ("assoc_years").
/// </summary>
public sealed class AssociationYear : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the short year code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the display name of the year.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the year kind ("associative", "sporting", "fiscal").</summary>
    public string Kind { get; set; } = "associative";

    /// <summary>Gets or sets the inclusive start date.</summary>
    public DateOnly StartsOn { get; set; }

    /// <summary>Gets or sets the inclusive end date.</summary>
    public DateOnly EndsOn { get; set; }

    /// <summary>Gets or sets the lifecycle status ("open", "closed").</summary>
    public string Status { get; set; } = "open";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
