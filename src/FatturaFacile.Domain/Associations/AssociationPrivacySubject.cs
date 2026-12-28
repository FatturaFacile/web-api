// <copyright file="AssociationPrivacySubject.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A person or organization with a data protection role; the personal data is encrypted ("assoc_privacy_subjects").</summary>
public sealed class AssociationPrivacySubject : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the data protection role.</summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>Gets or sets the encrypted name.</summary>
    public string NameProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets the encrypted representative.</summary>
    public string? RepresentativeProtected { get; set; }

    /// <summary>Gets or sets the encrypted tax code.</summary>
    public string? TaxCodeProtected { get; set; }

    /// <summary>Gets or sets the encrypted email.</summary>
    public string? EmailProtected { get; set; }

    /// <summary>Gets or sets the encrypted address.</summary>
    public string? AddressProtected { get; set; }

    /// <summary>Gets or sets the member identifier.</summary>
    public Guid? MemberId { get; set; }

    /// <summary>Gets or sets the scope of the appointment.</summary>
    public string? Scope { get; set; }

    /// <summary>Gets or sets the appointment day.</summary>
    public DateOnly? AppointedOn { get; set; }

    /// <summary>Gets or sets the end day.</summary>
    public DateOnly? EndedOn { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
