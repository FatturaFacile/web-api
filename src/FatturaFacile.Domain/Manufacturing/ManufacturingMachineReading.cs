// <copyright file="ManufacturingMachineReading.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A numeric reading of a machine (piece counter, spindle speed, energy, power).</summary>
public sealed class ManufacturingMachineReading : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the gateway.</summary>
    public Guid GatewayId { get; set; }

    /// <summary>Gets or sets the machine.</summary>
    public Guid MachineId { get; set; }

    /// <summary>Gets or sets the identifier that makes a resent reading harmless.</summary>
    public Guid ReadingUuid { get; set; }

    /// <summary>Gets or sets the signal.</summary>
    public string Signal { get; set; } = string.Empty;

    /// <summary>Gets or sets the value.</summary>
    public decimal Value { get; set; }

    /// <summary>Gets or sets the unit.</summary>
    public string? Unit { get; set; }

    /// <summary>Gets or sets when the value was sampled.</summary>
    public DateTime OccurredAt { get; set; }

    /// <summary>Gets or sets the operation running on the machine at that time.</summary>
    public Guid? ProductionOrderOperationId { get; set; }

    /// <summary>Gets or sets the JSON payload of the sample.</summary>
    public string? Payload { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
