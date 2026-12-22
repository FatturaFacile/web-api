// <copyright file="AssociationGuardianship.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Links a minor member to a guardian contact ("assoc_guardianships").
/// </summary>
public sealed class AssociationGuardianship : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the minor member identifier.</summary>
    public Guid MinorMemberId { get; set; }

    /// <summary>Gets or sets the guardian contact identifier.</summary>
    public Guid GuardianContactId { get; set; }

    /// <summary>Gets or sets the relationship ("parent", "tutor", etc.).</summary>
    public string Relationship { get; set; } = "parent";

    /// <summary>Gets or sets a value indicating whether this is the primary guardian.</summary>
    public bool IsPrimary { get; set; }

    /// <summary>Gets or sets the optional inclusive start date of guardianship.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the optional inclusive end date of guardianship.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>
    /// Determines whether the guardianship is active on the given date.
    /// </summary>
    /// <param name="today">The reference date.</param>
    /// <returns><see langword="true"/> when active on <paramref name="today"/>.</returns>
    public bool IsActiveOn(DateOnly today) =>
        (ValidFrom is null || ValidFrom <= today) && (ValidTo is null || ValidTo >= today);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
