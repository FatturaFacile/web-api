// <copyright file="ViDaDrrSubmissionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>A ViDA digital reporting record.</summary>
public sealed class ViDaDrrSubmissionDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the company.</summary>
    public Guid? TenantId { get; set; }

    /// <summary>Gets or sets the invoice.</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Gets or sets the invoice number.</summary>
    public string InvoiceNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the supply date.</summary>
    public DateOnly SupplyDate { get; set; }

    /// <summary>Gets or sets the seller country.</summary>
    public string SellerCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the buyer country.</summary>
    public string BuyerCountry { get; set; } = string.Empty;

    /// <summary>Gets or sets the buyer number.</summary>
    public string? BuyerVatNumber { get; set; }

    /// <summary>Gets or sets the regime.</summary>
    public string Regime { get; set; } = string.Empty;

    /// <summary>Gets or sets the taxable amount.</summary>
    public decimal TaxableAmount { get; set; }

    /// <summary>Gets or sets the tax amount.</summary>
    public decimal TaxAmount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the UNCL5305 category.</summary>
    public string Uncl5305CategoryCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the reported payload.</summary>
    public System.Text.Json.JsonElement DrrPayload { get; set; }

    /// <summary>Gets or sets the document digest.</summary>
    public string? En16931XmlHash { get; set; }

    /// <summary>Gets or sets the submission time.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets the acknowledgement time.</summary>
    public DateTime? AcknowledgedAt { get; set; }

    /// <summary>Gets or sets the rejection reason.</summary>
    public string? ErrorMessage { get; set; }

    /// <summary>Gets or sets the creation time.</summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>Gets or sets the last change.</summary>
    public DateTime? UpdatedAt { get; set; }
}
