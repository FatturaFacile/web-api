// <copyright file="ManufacturingMachineStateEvent.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A change of state of a machine reported by an edge gateway.</summary>
public sealed class ManufacturingMachineStateEvent : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the gateway.</summary>
    public Guid GatewayId { get; set; }

    /// <summary>Gets or sets the machine.</summary>
    public Guid MachineId { get; set; }

    /// <summary>Gets or sets the identifier that makes a resent event harmless.</summary>
    public Guid EventUuid { get; set; }

    /// <summary>Gets or sets the state.</summary>
    public string State { get; set; } = string.Empty;

    /// <summary>Gets or sets when the state began.</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>Gets or sets the operation running on the machine at that time.</summary>
    public Guid? ProductionOrderOperationId { get; set; }

    /// <summary>Gets or sets the JSON payload of the event.</summary>
    public string? Payload { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
