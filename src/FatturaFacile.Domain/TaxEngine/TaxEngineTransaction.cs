// <copyright file="TaxEngineTransaction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>A posted cross-border line ("tax_engine_cross_border_transactions"); a credit note has negative amounts.</summary>
public sealed class TaxEngineTransaction : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the invoice.</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Gets or sets the document number.</summary>
    public string DocumentNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the document type: "invoice" or "credit_note".</summary>
    public string DocumentType { get; set; } = "invoice";

    /// <summary>Gets or sets the document date.</summary>
    public DateOnly TransactionDate { get; set; }

    /// <summary>Gets or sets the day of the supply.</summary>
    public DateOnly SupplyDate { get; set; }

    /// <summary>Gets or sets the country of the seller.</summary>
    public string SellerCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the destination country.</summary>
    public string ShipToCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the buyer type.</summary>
    public string BuyerType { get; set; } = string.Empty;

    /// <summary>Gets or sets the product tax group.</summary>
    public string ProductGroup { get; set; } = string.Empty;

    /// <summary>Gets or sets the regime.</summary>
    public string Regime { get; set; } = TaxRegimes.None;

    /// <summary>Gets or sets the VAT code.</summary>
    public string? VatCode { get; set; }

    /// <summary>Gets or sets the tax category.</summary>
    public string? TaxCategory { get; set; }

    /// <summary>Gets or sets the SDI Natura code.</summary>
    public string? SdiNaturaCode { get; set; }

    /// <summary>Gets or sets the currency of the document.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the net amount in the document currency.</summary>
    public decimal NetAmount { get; set; }

    /// <summary>Gets or sets the net amount in euro.</summary>
    public decimal NetAmountEur { get; set; }

    /// <summary>Gets or sets the net amount in francs.</summary>
    public decimal NetAmountChf { get; set; }

    /// <summary>Gets or sets the VAT rate in percent.</summary>
    public decimal VatRate { get; set; }

    /// <summary>Gets or sets the VAT in euro.</summary>
    public decimal VatAmountEur { get; set; }

    /// <summary>Gets or sets a value indicating whether the line stays out of the domestic settlement.</summary>
    public bool LipeExcluded { get; set; }

    /// <summary>Gets or sets the OSS / IOSS return that declares the line.</summary>
    public Guid? OssReturnId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
