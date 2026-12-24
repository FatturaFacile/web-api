// <copyright file="ViDaDrrSubmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MultiCountryTaxEngine;

/// <summary>A ViDA digital reporting record ("vida_drr_submissions").</summary>
public sealed class ViDaDrrSubmission : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the invoice.</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Gets or sets the invoice number.</summary>
    public string InvoiceNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the supply date.</summary>
    public DateOnly SupplyDate { get; set; }

    /// <summary>Gets or sets the country of the seller.</summary>
    public string SellerCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the country of the buyer.</summary>
    public string BuyerCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the VAT number of the buyer.</summary>
    public string? BuyerVatNumber { get; set; }

    /// <summary>Gets or sets the tax regime.</summary>
    public string Regime { get; set; } = string.Empty;

    /// <summary>Gets or sets the taxable amount.</summary>
    public decimal TaxableAmount { get; set; }

    /// <summary>Gets or sets the tax amount.</summary>
    public decimal TaxAmount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string CurrencyCode { get; set; } = "EUR";

    /// <summary>Gets or sets the UNCL5305 category.</summary>
    public string Uncl5305CategoryCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the reported payload, as a JSON object.</summary>
    public string DrrPayload { get; set; } = "{}";

    /// <summary>Gets or sets the SHA-256 digest of the UBL document.</summary>
    public string? En16931XmlHash { get; set; }

    /// <summary>Gets or sets when the record was submitted.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets when the record was acknowledged.</summary>
    public DateTime? AcknowledgedAt { get; set; }

    /// <summary>Gets or sets the rejection reason.</summary>
    public string? ErrorMessage { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
