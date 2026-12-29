// <copyright file="ChildcareReferencePerson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Childcare;

/// <summary>A guardian, relative or authorised pick-up person of a child (table "cc_reference_persons").</summary>
public sealed class ChildcareReferencePerson : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the child.</summary>
    public Guid ChildId { get; set; }

    /// <summary>Gets or sets the encrypted full name.</summary>
    public string FullNameProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets the encrypted phone.</summary>
    public string? PhoneProtected { get; set; }

    /// <summary>Gets or sets the encrypted email.</summary>
    public string? EmailProtected { get; set; }

    /// <summary>Gets or sets the relationship.</summary>
    public string Relationship { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the person is a guardian.</summary>
    public bool IsGuardian { get; set; }

    /// <summary>Gets or sets a value indicating whether the person may pick the child up.</summary>
    public bool CanPickUp { get; set; }

    /// <summary>Gets or sets the contact that uses the family portal.</summary>
    public Guid? PortalContactId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
