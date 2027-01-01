// <copyright file="OptimizationRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The optimization record.</summary>
public abstract class OptimizationRecord : IEntity, ITenantEntity
{
    /// <summary>Gets or sets the id.</summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Gets or sets the tenant id.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the created at.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>Runs the assign tenant operation.</summary>
    /// <param name="tenantId">The tenant id.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Runs the ensure identity operation.</summary>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.NewGuid();
        }
    }
}
