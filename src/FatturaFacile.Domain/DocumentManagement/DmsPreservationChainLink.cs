// <copyright file="DmsPreservationChainLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>A link of the hash chain that anchors the closed preservation packages of a company, in order, so that none can be changed or removed unnoticed.</summary>
public sealed class DmsPreservationChainLink : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The hash a chain starts from: 64 zeros.</summary>
    public static readonly string GenesisHash = new('0', 64);

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the position in the chain, from 1.</summary>
    public int Sequence { get; set; }

    /// <summary>Gets or sets the anchored package.</summary>
    public Guid PackageId { get; set; }

    /// <summary>Gets or sets the hash of the package when it was anchored.</summary>
    public string PackageHash { get; set; } = string.Empty;

    /// <summary>Gets or sets the hash of the link before this one.</summary>
    public string PreviousLinkHash { get; set; } = string.Empty;

    /// <summary>Gets or sets the hash of this link.</summary>
    public string LinkHash { get; set; } = string.Empty;

    /// <summary>Gets or sets who anchored the package.</summary>
    public Guid? AnchoredBy { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
