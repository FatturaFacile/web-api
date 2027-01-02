// <copyright file="SelfBillingSourceLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>The claim of a run on one source record: its unique index makes double billing impossible.</summary>
public sealed class SelfBillingSourceLink : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the run.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the kind of source.</summary>
    public string SourceKind { get; set; } = string.Empty;

    /// <summary>Gets or sets the source record.</summary>
    public Guid SourceId { get; set; }

    /// <summary>Assigns the company.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
