// <copyright file="PosOrderLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PointOfSale;

/// <summary>A line of a till order (table "pos_order_lines").</summary>
public sealed class PosOrderLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the order.</summary>
    public Guid PosOrderId { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid ProductId { get; set; }

    /// <summary>Gets or sets the variant.</summary>
    public Guid? VariantId { get; set; }

    /// <summary>Gets or sets the lot or serial number picked at the till.</summary>
    public Guid? LotOrSerialId { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the barcode scanned.</summary>
    public string? BarcodeScanned { get; set; }

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the unit price without VAT.</summary>
    public decimal UnitPriceNet { get; set; }

    /// <summary>Gets or sets the discount in percent.</summary>
    public decimal DiscountPercent { get; set; }

    /// <summary>Gets or sets the VAT code, when one was chosen.</summary>
    public Guid? VatRateId { get; set; }

    /// <summary>Gets or sets the VAT rate in percent.</summary>
    public decimal VatRate { get; set; }

    /// <summary>Gets or sets the amount without VAT.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets the promotion discount already taken off <see cref="NetAmount"/>.</summary>
    public decimal PromotionDiscount { get; set; }

    /// <summary>Gets or sets the VAT amount.</summary>
    public decimal VatAmount { get; set; }

    /// <summary>Gets or sets the amount with VAT.</summary>
    public decimal LineTotalGross { get; set; }

    /// <summary>Gets or sets the position in the order.</summary>
    public int Position { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
