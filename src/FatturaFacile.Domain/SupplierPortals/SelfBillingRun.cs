// <copyright file="SelfBillingRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>A billing run: the sources of one agreement billed together in one document (Laravel "SelfBillingRun").</summary>
public sealed class SelfBillingRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the agreement.</summary>
    public Guid AgreementId { get; set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets MANUAL or SCHEDULED.</summary>
    public string Trigger { get; set; } = string.Empty;

    /// <summary>Gets or sets IT or CH.</summary>
    public string FiscalRegime { get; set; } = string.Empty;

    /// <summary>Gets or sets the FatturaPA document type.</summary>
    public string? DocumentType { get; set; }

    /// <summary>Gets or sets what is billed.</summary>
    public string SourceType { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day of the period.</summary>
    public DateOnly PeriodFrom { get; set; }

    /// <summary>Gets or sets the last day of the period.</summary>
    public DateOnly PeriodTo { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the language of the document.</summary>
    public string? DocumentLanguage { get; set; }

    /// <summary>Gets or sets the number of the document.</summary>
    public string? DocumentNumber { get; set; }

    /// <summary>Gets or sets the date of the document.</summary>
    public DateOnly? DocumentDate { get; set; }

    /// <summary>Gets or sets the year of the number.</summary>
    public int? SequenceYear { get; set; }

    /// <summary>Gets or sets the progressive number.</summary>
    public int? SequenceNumber { get; set; }

    /// <summary>Gets or sets the number of lines.</summary>
    public int LineCount { get; set; }

    /// <summary>Gets or sets the net total.</summary>
    public decimal TotalNet { get; set; }

    /// <summary>Gets or sets the VAT total.</summary>
    public decimal TotalTax { get; set; }

    /// <summary>Gets or sets the gross total.</summary>
    public decimal TotalGross { get; set; }

    /// <summary>Gets or sets the totals by VAT rate, as JSON.</summary>
    public string VatBreakdown { get; set; } = string.Empty;

    /// <summary>Gets or sets the payment reference.</summary>
    public string? PaymentReference { get; set; }

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly? PaymentDueDate { get; set; }

    /// <summary>Gets or sets the stored XML.</summary>
    public string? XmlPath { get; set; }

    /// <summary>Gets or sets the stored PDF.</summary>
    public string? PdfPath { get; set; }

    /// <summary>Gets or sets the stored structured document.</summary>
    public string? JsonPath { get; set; }

    /// <summary>Gets or sets the hash of the XML.</summary>
    public string? XmlSha256 { get; set; }

    /// <summary>Gets or sets the hash of the PDF.</summary>
    public string? PdfSha256 { get; set; }

    /// <summary>Gets or sets how often the files were built.</summary>
    public int GenerationCount { get; set; }

    /// <summary>Gets or sets the SDI file name.</summary>
    public string? SdiFileName { get; set; }

    /// <summary>Gets or sets the SDI progressive.</summary>
    public string? SdiProgressive { get; set; }

    /// <summary>Gets or sets the identifier of the channel.</summary>
    public string? SdiIdentifier { get; set; }

    /// <summary>Gets or sets the SDI state.</summary>
    public string? SdiStatus { get; set; }

    /// <summary>Gets or sets when it was sent.</summary>
    public DateTime? SdiSentAt { get; set; }

    /// <summary>Gets or sets when SDI answered.</summary>
    public DateTime? SdiOutcomeAt { get; set; }

    /// <summary>Gets or sets the SDI error.</summary>
    public string? SdiError { get; set; }

    /// <summary>Gets or sets when the files were built.</summary>
    public DateTime? GeneratedAt { get; set; }

    /// <summary>Gets or sets who built them.</summary>
    public Guid? GeneratedBy { get; set; }

    /// <summary>Gets or sets when it was issued.</summary>
    public DateTime? IssuedAt { get; set; }

    /// <summary>Gets or sets who issued it.</summary>
    public Guid? IssuedBy { get; set; }

    /// <summary>Gets or sets when it was cancelled.</summary>
    public DateTime? CancelledAt { get; set; }

    /// <summary>Gets or sets who cancelled it.</summary>
    public Guid? CancelledBy { get; set; }

    /// <summary>Gets or sets why it was cancelled.</summary>
    public string? CancelReason { get; set; }

    /// <summary>Assigns the company.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
