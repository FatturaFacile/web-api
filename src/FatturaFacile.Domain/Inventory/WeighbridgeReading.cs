// <copyright file="WeighbridgeReading.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Inventory;

/// <summary>
/// A value read from a weighbridge device (table "weighbridge_readings", Laravel "WeighbridgeReading"), sent by whatever integrates
/// the device. A ticket can take its weight from it.
/// </summary>
/// <param name="deviceCode">The code of the device.</param>
/// <param name="weightKg">The weight in kg.</param>
/// <param name="isStable">Whether the device reported a stable weight.</param>
/// <param name="readAt">When the weight was read (UTC).</param>
public sealed class WeighbridgeReading(string deviceCode, decimal weightKg, bool isStable, DateTime readAt) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest device code.</summary>
    public const int DeviceMaxLength = 50;

    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the code of the device.</summary>
    public string DeviceCode { get; } = deviceCode;

    /// <summary>Gets the weight in kg.</summary>
    public decimal WeightKg { get; } = weightKg;

    /// <summary>Gets a value indicating whether the weight was stable.</summary>
    public bool IsStable { get; } = isStable;

    /// <summary>Gets when the weight was read (UTC).</summary>
    public DateTime ReadAt { get; } = readAt;

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
