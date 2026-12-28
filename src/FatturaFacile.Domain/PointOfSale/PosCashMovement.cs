// <copyright file="PosCashMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PointOfSale;

/// <summary>Cash put into or taken out of the drawer during a shift (table "pos_cash_movements").</summary>
public sealed class PosCashMovement : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the shift.</summary>
    public Guid PosSessionId { get; set; }

    /// <summary>Gets or sets the client key that makes the request idempotent.</summary>
    public Guid ClientOfflineUuid { get; set; }

    /// <summary>Gets or sets who moved the cash.</summary>
    public Guid? UserId { get; set; }

    /// <summary>Gets or sets the movement type.</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount, always positive.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the reason.</summary>
    public string? Reason { get; set; }

    /// <summary>Gets or sets the reference.</summary>
    public string? Reference { get; set; }

    /// <summary>Gets or sets when the cash moved.</summary>
    public DateTime? OccurredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
