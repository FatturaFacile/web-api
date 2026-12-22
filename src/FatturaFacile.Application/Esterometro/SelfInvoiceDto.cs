// <copyright file="SelfInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Esterometro;

/// <summary>A self-invoice (Laravel "SelfInvoiceResource"). The file, the lines and the history are written only when they were loaded.</summary>
public sealed record SelfInvoiceDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the company.</summary>
    public Guid? TenantId { get; init; }

    /// <summary>Gets the supplier invoice that is integrated.</summary>
    public Guid? PassiveInvoiceId { get; init; }

    /// <summary>Gets the supplier contact.</summary>
    public Guid? SupplierId { get; init; }

    /// <summary>Gets the document type.</summary>
    public string DocumentType { get; init; } = string.Empty;

    /// <summary>Gets the description of the document type.</summary>
    public string DocumentTypeLabel { get; init; } = string.Empty;

    /// <summary>Gets the legal reference of the document type.</summary>
    public string LegalReference { get; init; } = string.Empty;

    /// <summary>Gets the type the classification suggested.</summary>
    public string? SuggestedDocumentType { get; init; }

    /// <summary>Gets a value indicating whether the type differs from the suggested one.</summary>
    public bool IsTypeOverridden { get; init; }

    /// <summary>Gets the reason of the override.</summary>
    public string? OverrideReason { get; init; }

    /// <summary>Gets the compliance warnings.</summary>
    public IReadOnlyList<ComplianceWarningDto> ComplianceWarnings { get; init; } = [];

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the transmission status.</summary>
    public string SdiStatus { get; init; } = string.Empty;

    /// <summary>Gets how close the deadline is.</summary>
    public string DeadlineUrgency { get; init; } = string.Empty;

    /// <summary>Gets the number of the document.</summary>
    public string DocumentNumber { get; init; } = string.Empty;

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the sequential number of the year.</summary>
    public int SequentialNumber { get; init; }

    /// <summary>Gets the sectional of the sales register.</summary>
    public string SectionalCode { get; init; } = string.Empty;

    /// <summary>Gets the date of the integration.</summary>
    public DateOnly IntegrationDate { get; init; }

    /// <summary>Gets the date of the operation.</summary>
    public DateOnly? OperationDate { get; init; }

    /// <summary>Gets the date of the receipt.</summary>
    public DateOnly? ReceiptDate { get; init; }

    /// <summary>Gets the deadline of the transmission.</summary>
    public DateOnly TransmissionDeadlineDate { get; init; }

    /// <summary>Gets what triggers a regularization.</summary>
    public string? RegularizationTrigger { get; init; }

    /// <summary>Gets the country of the supplier.</summary>
    public string SupplierCountryCode { get; init; } = string.Empty;

    /// <summary>Gets the region of the supplier.</summary>
    public string SupplierRegion { get; init; } = string.Empty;

    /// <summary>Gets the name of the supplier.</summary>
    public string SupplierName { get; init; } = string.Empty;

    /// <summary>Gets the VAT number of the supplier.</summary>
    public string? SupplierVatNumber { get; init; }

    /// <summary>Gets the fiscal code of the supplier.</summary>
    public string? SupplierFiscalCode { get; init; }

    /// <summary>Gets the address of the supplier.</summary>
    public SupplierAddressDto? SupplierAddress { get; init; }

    /// <summary>Gets the number of the supplier invoice.</summary>
    public string? OriginalInvoiceNumber { get; init; }

    /// <summary>Gets the date of the supplier invoice.</summary>
    public DateOnly? OriginalInvoiceDate { get; init; }

    /// <summary>Gets the SDI identifier of the supplier invoice.</summary>
    public string? OriginalSdiIdentifier { get; init; }

    /// <summary>Gets the currency of the supplier invoice.</summary>
    public string OriginalCurrency { get; init; } = string.Empty;

    /// <summary>Gets the net amount of the supplier invoice.</summary>
    public decimal OriginalNetAmount { get; init; }

    /// <summary>Gets the VAT of the supplier invoice.</summary>
    public decimal OriginalVatAmount { get; init; }

    /// <summary>Gets the total of the supplier invoice.</summary>
    public decimal OriginalGrossAmount { get; init; }

    /// <summary>Gets the exchange rate to the euro.</summary>
    public decimal ExchangeRate { get; init; }

    /// <summary>Gets the day of the exchange rate.</summary>
    public DateOnly? ExchangeRateDate { get; init; }

    /// <summary>Gets where the rate comes from.</summary>
    public string ExchangeRateSource { get; init; } = string.Empty;

    /// <summary>Gets the currency of the document.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the taxable amount in euro.</summary>
    public decimal TaxableAmountEur { get; init; }

    /// <summary>Gets the VAT in euro.</summary>
    public decimal VatAmountEur { get; init; }

    /// <summary>Gets the VAT that can be deducted.</summary>
    public decimal DeductibleVatEur { get; init; }

    /// <summary>Gets the VAT that cannot be deducted.</summary>
    public decimal NonDeductibleVatEur { get; init; }

    /// <summary>Gets the total in euro.</summary>
    public decimal GrossAmountEur { get; init; }

    /// <summary>Gets the issuer of the document.</summary>
    public string SoggettoEmittente { get; init; } = string.Empty;

    /// <summary>Gets the recipient code.</summary>
    public string RecipientCode { get; init; } = string.Empty;

    /// <summary>Gets the identifier SDI gave to the transmission.</summary>
    public string? SdiIdentificativo { get; init; }

    /// <summary>Gets the name of the file.</summary>
    public string? SdiFilename { get; init; }

    /// <summary>Gets the FatturaPA file; written only when it is asked for.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? XmlContent { get; init; }

    /// <summary>Gets the SHA-256 of the file.</summary>
    public string? XmlSha256 { get; init; }

    /// <summary>Gets when the channel accepted the file.</summary>
    public DateTime? SentAt { get; init; }

    /// <summary>Gets when SDI delivered the file.</summary>
    public DateTime? DeliveredAt { get; init; }

    /// <summary>Gets when SDI discarded the file.</summary>
    public DateTime? RejectedAt { get; init; }

    /// <summary>Gets the code of the discard.</summary>
    public string? RejectionCode { get; init; }

    /// <summary>Gets the reason of the discard.</summary>
    public string? RejectionDescription { get; init; }

    /// <summary>Gets the line of the sales register.</summary>
    public Guid? SalesVatEntryId { get; init; }

    /// <summary>Gets the line of the purchase register.</summary>
    public Guid? PurchaseVatEntryId { get; init; }

    /// <summary>Gets the ledger entry.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets a value indicating whether the VAT registers were posted.</summary>
    public bool IsVatReconciled { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the lines; written only when they were loaded.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<SelfInvoiceLineDto>? Lines { get; init; }

    /// <summary>Gets the history; written only when it was loaded.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<SelfInvoiceSdiLogDto>? SdiLogs { get; init; }

    /// <summary>Gets when the row was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when the row was changed.</summary>
    public DateTime? UpdatedAt { get; init; }
}
