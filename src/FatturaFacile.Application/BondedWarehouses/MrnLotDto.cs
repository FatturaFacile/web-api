// <copyright file="MrnLotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// A bonded MRN lot; the discharges are filled by the detail only.
/// </summary>
public sealed class MrnLotDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the authorization.</summary>
    public Guid AuthorizationId { get; set; }

    /// <summary>Gets or sets the authorization code.</summary>
    public string? AuthorizationCode { get; set; }

    /// <summary>Gets or sets the regime.</summary>
    public string? RegimeType { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string? Currency { get; set; }

    /// <summary>Gets or sets the MRN.</summary>
    public string MrnNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the item number.</summary>
    public int MrnItemNumber { get; set; }

    /// <summary>Gets or sets the declaration type.</summary>
    public string DeclarationType { get; set; } = string.Empty;

    /// <summary>Gets or sets the entry date.</summary>
    public DateOnly EntryDate { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the warehouse management lot.</summary>
    public Guid? WmsLotId { get; set; }

    /// <summary>Gets or sets the TARIC code.</summary>
    public string TaricHsCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the country of origin.</summary>
    public string CountryOfOrigin { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the origin is preferential.</summary>
    public bool PreferentialOrigin { get; set; }

    /// <summary>Gets or sets the preferential agreement.</summary>
    public string? PreferentialAgreementCode { get; set; }

    /// <summary>Gets or sets the quantity entered.</summary>
    [FixedScaleDecimal(4)]
    public decimal InitialQuantity { get; set; }

    /// <summary>Gets or sets the quantity left.</summary>
    [FixedScaleDecimal(4)]
    public decimal RemainingQuantity { get; set; }

    /// <summary>Gets or sets the unit of measure.</summary>
    public string UnitOfMeasure { get; set; } = string.Empty;

    /// <summary>Gets or sets the net weight entered.</summary>
    [FixedScaleDecimal(3)]
    public decimal InitialNetWeightKg { get; set; }

    /// <summary>Gets or sets the net weight left.</summary>
    [FixedScaleDecimal(3)]
    public decimal RemainingNetWeightKg { get; set; }

    /// <summary>Gets or sets the gross weight entered.</summary>
    [FixedScaleDecimal(3)]
    public decimal InitialGrossWeightKg { get; set; }

    /// <summary>Gets or sets the gross weight left.</summary>
    [FixedScaleDecimal(3)]
    public decimal RemainingGrossWeightKg { get; set; }

    /// <summary>Gets or sets the customs value.</summary>
    [FixedScaleDecimal(2)]
    public decimal CustomsStatisticalValue { get; set; }

    /// <summary>Gets or sets the duty rate.</summary>
    [FixedScaleDecimal(4)]
    public decimal DutyRatePercent { get; set; }

    /// <summary>Gets or sets the VAT rate.</summary>
    [FixedScaleDecimal(4)]
    public decimal VatRatePercent { get; set; }

    /// <summary>Gets or sets the suspended duty.</summary>
    [FixedScaleDecimal(2)]
    public decimal SuspendedDutyAmount { get; set; }

    /// <summary>Gets or sets the suspended VAT.</summary>
    [FixedScaleDecimal(2)]
    public decimal SuspendedVatAmount { get; set; }

    /// <summary>Gets or sets the guarantee engaged.</summary>
    [FixedScaleDecimal(2)]
    public decimal CguEngagedAmount { get; set; }

    /// <summary>Gets or sets the customs status.</summary>
    public string CustomsStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets the discharges.</summary>
    public IReadOnlyList<DischargeMovementDto>? Discharges { get; set; }
}
