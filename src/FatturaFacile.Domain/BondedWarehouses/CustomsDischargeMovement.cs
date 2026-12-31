// <copyright file="CustomsDischargeMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BondedWarehouses;

/// <summary>
/// The append-only trail of a discharge or usual handling operation on an MRN lot ("customs_discharge_movements").
/// </summary>
public sealed class CustomsDischargeMovement : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the authorization.</summary>
    public Guid AuthorizationId { get; set; }

    /// <summary>Gets or sets the lot.</summary>
    public Guid MrnLotId { get; set; }

    /// <summary>Gets or sets the discharge type.</summary>
    public string DischargeType { get; set; } = string.Empty;

    /// <summary>Gets or sets the MRN of the discharge declaration.</summary>
    public string? DischargeMrnNumber { get; set; }

    /// <summary>Gets or sets the discharge date.</summary>
    public DateOnly DischargeDate { get; set; }

    /// <summary>Gets or sets the allocation method.</summary>
    public string AllocationMethod { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity.</summary>
    public decimal DischargedQuantity { get; set; }

    /// <summary>Gets or sets the net weight.</summary>
    public decimal DischargedNetWeightKg { get; set; }

    /// <summary>Gets or sets the customs value released.</summary>
    public decimal ReleasedCustomsValue { get; set; }

    /// <summary>Gets or sets the duty that became due.</summary>
    public decimal PaidDutyAmount { get; set; }

    /// <summary>Gets or sets the VAT that became due.</summary>
    public decimal PaidVatAmount { get; set; }

    /// <summary>Gets or sets the duty extinguished.</summary>
    public decimal ExtinguishedDutyAmount { get; set; }

    /// <summary>Gets or sets the VAT extinguished.</summary>
    public decimal ExtinguishedVatAmount { get; set; }

    /// <summary>Gets or sets the guarantee released.</summary>
    public decimal CguReleasedAmount { get; set; }

    /// <summary>Gets or sets the usual handling operation.</summary>
    public string? UsualHandlingCode { get; set; }

    /// <summary>Gets or sets the usual handling notes.</summary>
    public string? UsualHandlingNotes { get; set; }

    /// <summary>Gets or sets the customs declaration documenting the discharge.</summary>
    public Guid? CustomsProspectusDocumentId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
