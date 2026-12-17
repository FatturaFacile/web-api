// <copyright file="ManufacturingMesOeeSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>The latest OEE or piece count snapshot the MES Core sent for a machine and scope.</summary>
public sealed class ManufacturingMesOeeSnapshot : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the machine.</summary>
    public Guid MachineId { get; set; }

    /// <summary>Gets or sets the production order operation.</summary>
    public Guid? ProductionOrderOperationId { get; set; }

    /// <summary>Gets or sets the scope: Shift, Order or Count.</summary>
    public string Scope { get; set; } = string.Empty;

    /// <summary>Gets or sets the key inside the scope.</summary>
    public string ScopeKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the revision; older ones are discarded.</summary>
    public long Revision { get; set; }

    /// <summary>Gets or sets the OEE policy version.</summary>
    public int PolicyVersion { get; set; }

    /// <summary>Gets or sets the JSON metrics.</summary>
    public string Metrics { get; set; } = "{}";

    /// <summary>Gets or sets the event time the metrics refer to.</summary>
    public DateTime AsOfEventTime { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
