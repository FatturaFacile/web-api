// <copyright file="AssociationDonor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A donor; the personal data is encrypted ("assoc_donors").</summary>
public sealed class AssociationDonor : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the kind ("person", "organization").</summary>
    public string Kind { get; set; } = "person";

    /// <summary>Gets or sets the member identifier.</summary>
    public Guid? MemberId { get; set; }

    /// <summary>Gets or sets the contact identifier.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the encrypted name.</summary>
    public string NameProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets the encrypted tax code.</summary>
    public string? TaxCodeProtected { get; set; }

    /// <summary>Gets or sets the blind index of the tax code.</summary>
    public string? TaxCodeHash { get; set; }

    /// <summary>Gets or sets the encrypted email.</summary>
    public string? EmailProtected { get; set; }

    /// <summary>Gets or sets the encrypted address.</summary>
    public string? AddressProtected { get; set; }

    /// <summary>Gets or sets the encrypted notes.</summary>
    public string? NotesProtected { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
