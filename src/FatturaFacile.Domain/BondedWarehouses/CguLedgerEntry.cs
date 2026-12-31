// <copyright file="CguLedgerEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BondedWarehouses;

/// <summary>
/// An append-only engagement or release of the comprehensive guarantee ("customs_cgu_guarantee_ledger").
/// </summary>
public sealed class CguLedgerEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the authorization.</summary>
    public Guid AuthorizationId { get; set; }

    /// <summary>Gets or sets the reference type.</summary>
    public string ReferenceType { get; set; } = string.Empty;

    /// <summary>Gets or sets the referenced lot or movement.</summary>
    public Guid? ReferenceId { get; set; }

    /// <summary>Gets or sets the direction.</summary>
    public string MovementDirection { get; set; } = string.Empty;

    /// <summary>Gets or sets the duty.</summary>
    public decimal DutyAmount { get; set; }

    /// <summary>Gets or sets the VAT.</summary>
    public decimal VatAmount { get; set; }

    /// <summary>Gets or sets the signed change of the guarantee in use.</summary>
    public decimal TotalCguDelta { get; set; }

    /// <summary>Gets or sets the guarantee in use after the movement.</summary>
    public decimal RunningUtilizedBalance { get; set; }

    /// <summary>Gets or sets the guarantee available after the movement.</summary>
    public decimal RemainingPlafond { get; set; }

    /// <summary>Gets or sets the time of the movement (UTC).</summary>
    public DateTime RecordedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
