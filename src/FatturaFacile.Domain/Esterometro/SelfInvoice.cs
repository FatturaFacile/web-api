// <copyright file="SelfInvoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Esterometro;

/// <summary>
/// A self-invoice or integration of a supplier invoice (TD16 to TD28), table "self_invoices" (Laravel "SelfInvoice"). The amounts in
/// euro are the sum of its lines; the original amounts are those of the supplier invoice in its own currency.
/// </summary>
public sealed class SelfInvoice : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier invoice that is integrated.</summary>
    public Guid? PassiveInvoiceId { get; set; }

    /// <summary>Gets or sets the envelope of the file handed to SDI.</summary>
    public Guid? LinkedFpaDocumentId { get; set; }

    /// <summary>Gets or sets the supplier contact.</summary>
    public Guid? SupplierId { get; set; }

    /// <summary>Gets or sets the document type, see <see cref="SelfInvoiceDocumentTypes"/>.</summary>
    public string DocumentType { get; set; } = SelfInvoiceDocumentTypes.Td17;

    /// <summary>Gets or sets the type the classification suggested.</summary>
    public string? SuggestedDocumentType { get; set; }

    /// <summary>Gets or sets a value indicating whether the type differs from the suggested one.</summary>
    public bool IsTypeOverridden { get; set; }

    /// <summary>Gets or sets the reason of the override.</summary>
    public string? OverrideReason { get; set; }

    /// <summary>Gets or sets the compliance warnings, as a JSON array.</summary>
    public string? ComplianceWarnings { get; set; }

    /// <summary>Gets or sets the status, see <see cref="SelfInvoiceStatuses"/>.</summary>
    public string Status { get; set; } = SelfInvoiceStatuses.Draft;

    /// <summary>Gets or sets the transmission status, see <see cref="SdiTransmissionStatuses"/>.</summary>
    public string SdiStatus { get; set; } = SdiTransmissionStatuses.Draft;

    /// <summary>Gets or sets the number of the document.</summary>
    public string DocumentNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the fiscal year of the number.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the sequential number of the year.</summary>
    public int SequentialNumber { get; set; }

    /// <summary>Gets or sets the code of the sectional of the sales register.</summary>
    public string SectionalCode { get; set; } = SelfInvoiceSetting.DefaultSalesSection;

    /// <summary>Gets or sets the date of the integration.</summary>
    public DateOnly IntegrationDate { get; set; }

    /// <summary>Gets or sets the date of the operation.</summary>
    public DateOnly? OperationDate { get; set; }

    /// <summary>Gets or sets the date the supplier invoice was received.</summary>
    public DateOnly? ReceiptDate { get; set; }

    /// <summary>Gets or sets the statutory date by which the file has to be transmitted.</summary>
    public DateOnly TransmissionDeadlineDate { get; set; }

    /// <summary>Gets or sets what triggers a regularization.</summary>
    public string? RegularizationTrigger { get; set; }

    /// <summary>Gets or sets the country of the supplier.</summary>
    public string SupplierCountryCode { get; set; } = "IT";

    /// <summary>Gets or sets the region of the supplier, see <see cref="EsterometroRegions"/>.</summary>
    public string SupplierRegion { get; set; } = EsterometroRegions.Italy;

    /// <summary>Gets or sets the name of the supplier.</summary>
    public string SupplierName { get; set; } = string.Empty;

    /// <summary>Gets or sets the VAT number of the supplier.</summary>
    public string? SupplierVatNumber { get; set; }

    /// <summary>Gets or sets the fiscal code of the supplier.</summary>
    public string? SupplierFiscalCode { get; set; }

    /// <summary>Gets or sets the address of the supplier, as a JSON object.</summary>
    public string? SupplierAddress { get; set; }

    /// <summary>Gets or sets the number of the supplier invoice.</summary>
    public string? OriginalInvoiceNumber { get; set; }

    /// <summary>Gets or sets the date of the supplier invoice.</summary>
    public DateOnly? OriginalInvoiceDate { get; set; }

    /// <summary>Gets or sets the SDI identifier of the supplier invoice.</summary>
    public string? OriginalSdiIdentifier { get; set; }

    /// <summary>Gets or sets the currency of the supplier invoice.</summary>
    public string OriginalCurrency { get; set; } = "EUR";

    /// <summary>Gets or sets the net amount of the supplier invoice.</summary>
    public decimal OriginalNetAmount { get; set; }

    /// <summary>Gets or sets the VAT of the supplier invoice.</summary>
    public decimal OriginalVatAmount { get; set; }

    /// <summary>Gets or sets the total of the supplier invoice.</summary>
    public decimal OriginalGrossAmount { get; set; }

    /// <summary>Gets or sets the exchange rate to the euro.</summary>
    public decimal ExchangeRate { get; set; } = 1m;

    /// <summary>Gets or sets the day of the exchange rate.</summary>
    public DateOnly? ExchangeRateDate { get; set; }

    /// <summary>Gets or sets where the rate comes from: "EUR" (no conversion), "manual" or "ECB".</summary>
    public string ExchangeRateSource { get; set; } = "EUR";

    /// <summary>Gets or sets the currency of the document: always the euro.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the taxable amount in euro.</summary>
    public decimal TaxableAmountEur { get; set; }

    /// <summary>Gets or sets the VAT in euro.</summary>
    public decimal VatAmountEur { get; set; }

    /// <summary>Gets or sets the VAT that can be deducted, in euro.</summary>
    public decimal DeductibleVatEur { get; set; }

    /// <summary>Gets or sets the VAT that cannot be deducted, in euro.</summary>
    public decimal NonDeductibleVatEur { get; set; }

    /// <summary>Gets or sets the total in euro.</summary>
    public decimal GrossAmountEur { get; set; }

    /// <summary>Gets or sets the issuer of the document, "CC" or "TZ".</summary>
    public string SoggettoEmittente { get; set; } = SelfInvoiceDocumentTypes.BuyerIssuer;

    /// <summary>Gets or sets the recipient code written in the file.</summary>
    public string RecipientCode { get; set; } = SelfInvoiceSetting.DefaultRecipient;

    /// <summary>Gets or sets the identifier SDI gave to the transmission.</summary>
    public string? SdiIdentificativo { get; set; }

    /// <summary>Gets or sets the name of the file sent to SDI.</summary>
    public string? SdiFilename { get; set; }

    /// <summary>Gets or sets the progressive of the transmission.</summary>
    public string? SdiProgressive { get; set; }

    /// <summary>Gets or sets the FatturaPA file.</summary>
    public string? XmlContent { get; set; }

    /// <summary>Gets or sets the SHA-256 of the file.</summary>
    public string? XmlSha256 { get; set; }

    /// <summary>Gets or sets where the signed file is stored.</summary>
    public string? SignedStoragePath { get; set; }

    /// <summary>Gets or sets when the file was accepted by the channel.</summary>
    public DateTime? SentAt { get; set; }

    /// <summary>Gets or sets when SDI delivered the file.</summary>
    public DateTime? DeliveredAt { get; set; }

    /// <summary>Gets or sets when SDI discarded the file.</summary>
    public DateTime? RejectedAt { get; set; }

    /// <summary>Gets or sets the code of the discard.</summary>
    public string? RejectionCode { get; set; }

    /// <summary>Gets or sets the reason of the discard or of the failure.</summary>
    public string? RejectionDescription { get; set; }

    /// <summary>Gets or sets the line of the sales register.</summary>
    public Guid? SalesVatEntryId { get; set; }

    /// <summary>Gets or sets the line of the purchase register.</summary>
    public Guid? PurchaseVatEntryId { get; set; }

    /// <summary>Gets or sets the ledger entry.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets a value indicating whether the VAT registers were posted.</summary>
    public bool IsVatReconciled { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
