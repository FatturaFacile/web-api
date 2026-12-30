// <copyright file="DischargeMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// A discharge movement of a lot.
/// </summary>
public sealed class DischargeMovementDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the authorization.</summary>
    public Guid AuthorizationId { get; set; }

    /// <summary>Gets or sets the lot.</summary>
    public Guid MrnLotId { get; set; }

    /// <summary>Gets or sets the discharge type.</summary>
    public string DischargeType { get; set; } = string.Empty;

    /// <summary>Gets or sets the discharge MRN.</summary>
    public string? DischargeMrnNumber { get; set; }

    /// <summary>Gets or sets the date.</summary>
    public DateOnly DischargeDate { get; set; }

    /// <summary>Gets or sets the allocation method.</summary>
    public string AllocationMethod { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity.</summary>
    [FixedScaleDecimal(4)]
    public decimal DischargedQuantity { get; set; }

    /// <summary>Gets or sets the net weight.</summary>
    [FixedScaleDecimal(3)]
    public decimal DischargedNetWeightKg { get; set; }

    /// <summary>Gets or sets the customs value released.</summary>
    [FixedScaleDecimal(2)]
    public decimal ReleasedCustomsValue { get; set; }

    /// <summary>Gets or sets the duty due.</summary>
    [FixedScaleDecimal(2)]
    public decimal PaidDutyAmount { get; set; }

    /// <summary>Gets or sets the VAT due.</summary>
    [FixedScaleDecimal(2)]
    public decimal PaidVatAmount { get; set; }

    /// <summary>Gets or sets the duty extinguished.</summary>
    [FixedScaleDecimal(2)]
    public decimal ExtinguishedDutyAmount { get; set; }

    /// <summary>Gets or sets the VAT extinguished.</summary>
    [FixedScaleDecimal(2)]
    public decimal ExtinguishedVatAmount { get; set; }

    /// <summary>Gets or sets the guarantee released.</summary>
    [FixedScaleDecimal(2)]
    public decimal CguReleasedAmount { get; set; }

    /// <summary>Gets or sets the usual handling operation.</summary>
    public string? UsualHandlingCode { get; set; }

    /// <summary>Gets or sets the usual handling notes.</summary>
    public string? UsualHandlingNotes { get; set; }

    /// <summary>Gets or sets the documenting customs declaration.</summary>
    public Guid? CustomsProspectusDocumentId { get; set; }

    /// <summary>Gets or sets who recorded it.</summary>
    public Guid? CreatedBy { get; set; }
}
