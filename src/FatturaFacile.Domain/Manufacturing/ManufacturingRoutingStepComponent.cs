// <copyright file="ManufacturingRoutingStepComponent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A bill of materials line consumed by a routing operation.</summary>
public sealed class ManufacturingRoutingStepComponent : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the operation.</summary>
    public Guid OperationId { get; set; }

    /// <summary>Gets or sets the bill of materials line.</summary>
    public Guid BomComponentId { get; set; }

    /// <summary>Gets or sets a value indicating whether the line is issued when the operation completes.</summary>
    public bool BackflushOnCompletion { get; set; } = true;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
