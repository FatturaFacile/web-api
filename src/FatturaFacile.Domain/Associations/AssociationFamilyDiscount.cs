// <copyright file="AssociationFamilyDiscount.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A discount from the n-th person of a family on the same fee plan ("assoc_family_discounts").
/// </summary>
public sealed class AssociationFamilyDiscount : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the family position the discount starts from.</summary>
    public int FromPosition { get; set; }

    /// <summary>Gets or sets the percentage.</summary>
    public decimal Percentage { get; set; }

    /// <summary>Gets or sets a value indicating whether the discount is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
