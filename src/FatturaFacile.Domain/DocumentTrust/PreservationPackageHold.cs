// <copyright file="PreservationPackageHold.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>A legal hold that keeps a preservation package from being disposed of.</summary>
public sealed class PreservationPackageHold : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the reason of the hold.</summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>Gets or sets the package.</summary>
    public Guid PackageId { get; set; }

    /// <summary>Gets or sets who placed the hold.</summary>
    public Guid? PlacedBy { get; set; }

    /// <summary>Gets or sets when the hold was placed.</summary>
    public DateTime PlacedAt { get; set; }

    /// <summary>Gets or sets who released the hold.</summary>
    public Guid? ReleasedBy { get; set; }

    /// <summary>Gets or sets when the hold was released; empty while it is in force.</summary>
    public DateTime? ReleasedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
