// <copyright file="VatRegisterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Row of the IVA warehouse register.
/// </summary>
public sealed class VatRegisterDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the warehouse authorization.</summary>
    public Guid AuthorizationId { get; set; }

    /// <summary>Gets or sets the progressive number.</summary>
    public int RegisterProgressiveNumber { get; set; }

    /// <summary>Gets or sets the movement type.</summary>
    public string MovementType { get; set; } = string.Empty;

    /// <summary>Gets or sets the movement date.</summary>
    public DateOnly MovementDate { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the lot reference.</summary>
    public string? LotReference { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    [FixedScaleDecimal(4)]
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the value of the goods.</summary>
    [FixedScaleDecimal(2)]
    public decimal BaseGoodsValue { get; set; }

    /// <summary>Gets or sets the value of the services.</summary>
    [FixedScaleDecimal(2)]
    public decimal StorageAndProcessingServicesValue { get; set; }

    /// <summary>Gets or sets the taxable base.</summary>
    [FixedScaleDecimal(2)]
    public decimal TotalTaxableExtractionBase { get; set; }

    /// <summary>Gets or sets the VAT rate.</summary>
    [FixedScaleDecimal(4)]
    public decimal VatRatePercent { get; set; }

    /// <summary>Gets or sets the VAT.</summary>
    [FixedScaleDecimal(2)]
    public decimal VatAmount { get; set; }

    /// <summary>Gets or sets the self-invoice.</summary>
    public Guid? SelfInvoiceId { get; set; }

    /// <summary>Gets or sets the SdI document type.</summary>
    public string SdiDocumentType { get; set; } = string.Empty;

    /// <summary>Gets or sets the F24 reference.</summary>
    public string? F24PaymentReference { get; set; }

    /// <summary>Gets or sets the F24 date.</summary>
    public DateOnly? F24PaymentDate { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }
}
