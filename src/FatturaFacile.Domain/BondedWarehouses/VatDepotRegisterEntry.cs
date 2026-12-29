// <copyright file="VatDepotRegisterEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.BondedWarehouses;

/// <summary>
/// Row of the load and unload register of an IVA warehouse (Art. 50-bis DL 331/1993), numbered progressively per warehouse.
/// </summary>
public sealed class VatDepotRegisterEntry : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the warehouse authorization.</summary>
    public Guid AuthorizationId { get; set; }

    /// <summary>Gets or sets the progressive number inside the warehouse.</summary>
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
    public decimal Quantity { get; set; }

    /// <summary>Gets or sets the value of the goods.</summary>
    public decimal BaseGoodsValue { get; set; }

    /// <summary>Gets or sets the value of the storage and processing services.</summary>
    public decimal StorageAndProcessingServicesValue { get; set; }

    /// <summary>Gets or sets the taxable base of an extraction.</summary>
    public decimal TotalTaxableExtractionBase { get; set; }

    /// <summary>Gets or sets the VAT rate.</summary>
    public decimal VatRatePercent { get; set; }

    /// <summary>Gets or sets the VAT.</summary>
    public decimal VatAmount { get; set; }

    /// <summary>Gets or sets the self-invoice of an extraction.</summary>
    public Guid? SelfInvoiceId { get; set; }

    /// <summary>Gets or sets the SdI document type of the self-invoice.</summary>
    public string SdiDocumentType { get; set; } = BondedWarehouseVocabulary.SdiNone;

    /// <summary>Gets or sets the F24 payment reference.</summary>
    public string? F24PaymentReference { get; set; }

    /// <summary>Gets or sets the F24 payment date.</summary>
    public DateOnly? F24PaymentDate { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
