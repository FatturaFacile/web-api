// <copyright file="GoodsReceivingToleranceSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// A delivery tolerance of the tenant, a supplier, an item or an order line (table "goods_receiving_tolerance_settings").
/// </summary>
/// <param name="scopeType">The scope (see <see cref="DeliveryToleranceScopes"/>).</param>
/// <param name="scopeId">The record of the scope, <see langword="null"/> for the tenant default.</param>
public sealed class GoodsReceivingToleranceSetting(string scopeType, Guid? scopeId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the scope.</summary>
    public string ScopeType { get; } = DeliveryToleranceScopes.IsValid(scopeType)
        ? scopeType
        : throw new ArgumentOutOfRangeException(nameof(scopeType), scopeType, "Unknown tolerance scope.");

    /// <summary>Gets the record of the scope.</summary>
    public Guid? ScopeId { get; } = scopeId;

    /// <summary>Gets the over-delivery tolerance in percent.</summary>
    public decimal OverDeliveryTolerancePct { get; private set; }

    /// <summary>Gets the under-delivery tolerance in percent.</summary>
    public decimal UnderDeliveryTolerancePct { get; private set; }

    /// <summary>Gets the enforcement mode (see <see cref="EnforcementModes"/>).</summary>
    public string EnforcementMode { get; private set; } = EnforcementModes.Warn;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the tolerances and the enforcement mode.
    /// </summary>
    /// <param name="overPct">The over-delivery tolerance, 0 to 100.</param>
    /// <param name="underPct">The under-delivery tolerance, 0 to 100.</param>
    /// <param name="mode">The enforcement mode.</param>
    /// <exception cref="ArgumentOutOfRangeException">The enforcement mode is unknown.</exception>
    public void Set(decimal overPct, decimal underPct, string mode)
    {
        OverDeliveryTolerancePct = overPct;
        UnderDeliveryTolerancePct = underPct;
        EnforcementMode = EnforcementModes.IsValid(mode) ? mode : throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown enforcement mode.");
    }
}
