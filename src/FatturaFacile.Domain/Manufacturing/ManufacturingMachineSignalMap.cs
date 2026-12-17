// <copyright file="ManufacturingMachineSignalMap.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>The mapping of a protocol signal (OPC UA node, MQTT topic, Modbus register) to a signal of a machine.</summary>
public sealed class ManufacturingMachineSignalMap : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The signal that carries the machine state.</summary>
    public const string StateSignal = "state";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the machine.</summary>
    public Guid MachineId { get; set; }

    /// <summary>Gets or sets the gateway, or null for every gateway.</summary>
    public Guid? GatewayId { get; set; }

    /// <summary>Gets or sets the protocol.</summary>
    public string Protocol { get; set; } = string.Empty;

    /// <summary>Gets or sets the node, topic filter or register.</summary>
    public string SourceKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the machine signal.</summary>
    public string Signal { get; set; } = string.Empty;

    /// <summary>Gets or sets the register data type.</summary>
    public string? DataType { get; set; }

    /// <summary>Gets or sets the word order of two register values.</summary>
    public string WordOrder { get; set; } = "big";

    /// <summary>Gets or sets the factor applied to numeric values.</summary>
    public decimal ScaleFactor { get; set; } = 1m;

    /// <summary>Gets or sets the offset added to numeric values.</summary>
    public decimal OffsetValue { get; set; }

    /// <summary>Gets or sets the dotted path of the value inside a structured payload.</summary>
    public string? ValuePath { get; set; }

    /// <summary>Gets or sets the JSON object that maps raw values to machine states.</summary>
    public string? StateMap { get; set; }

    /// <summary>Gets or sets the unit of the readings.</summary>
    public string? Unit { get; set; }

    /// <summary>Gets or sets a value indicating whether the mapping is used.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
