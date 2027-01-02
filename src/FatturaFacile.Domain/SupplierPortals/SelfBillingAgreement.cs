// <copyright file="SelfBillingAgreement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>The formal agreement under which the company issues invoices (or credit documents) on behalf of a supplier (Laravel "SelfBillingAgreement").</summary>
public sealed class SelfBillingAgreement : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the number.</summary>
    public string AgreementNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the status, one of <see cref="SelfBillingVocabulary"/>.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets IT or CH.</summary>
    public string FiscalRegime { get; set; } = string.Empty;

    /// <summary>Gets or sets TD01 or TD20 for Italy.</summary>
    public string? DocumentType { get; set; }

    /// <summary>Gets or sets what is billed, RECEIPTS or SAL.</summary>
    public string SourceType { get; set; } = string.Empty;

    /// <summary>Gets or sets how often the scheduler bills.</summary>
    public string Frequency { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly EffectiveFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? EffectiveTo { get; set; }

    /// <summary>Gets or sets the prefix of the numbering series.</summary>
    public string SeriesPrefix { get; set; } = string.Empty;

    /// <summary>Gets or sets the next number of the series.</summary>
    public int SeriesNextNumber { get; set; }

    /// <summary>Gets or sets the year of the last number.</summary>
    public int? SeriesYear { get; set; }

    /// <summary>Gets or sets a value indicating whether the series restarts every year.</summary>
    public bool SeriesYearlyReset { get; set; }

    /// <summary>Gets or sets the digits of the number.</summary>
    public int SeriesPadding { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the language of the documents.</summary>
    public string? DocumentLanguage { get; set; }

    /// <summary>Gets or sets the Italian regime of the supplier, RF01 and so on.</summary>
    public string? SupplierFiscalRegime { get; set; }

    /// <summary>Gets or sets the VAT rate of work statements.</summary>
    public decimal? DefaultVatRate { get; set; }

    /// <summary>Gets or sets the VAT nature of lines without VAT.</summary>
    public string? DefaultVatNature { get; set; }

    /// <summary>Gets or sets the legal reference of lines without VAT.</summary>
    public string? VatLegalReference { get; set; }

    /// <summary>Gets or sets the payment term in days.</summary>
    public int PaymentTermsDays { get; set; }

    /// <summary>Gets or sets the payment term code.</summary>
    public string? PaymentTermsCode { get; set; }

    /// <summary>Gets or sets the day the supplier signed.</summary>
    public DateOnly? AcceptanceSignedOn { get; set; }

    /// <summary>Gets or sets the reference of the signature.</summary>
    public string? AcceptanceReference { get; set; }

    /// <summary>Gets or sets the stored signed document.</summary>
    public string? AcceptanceDocumentPath { get; set; }

    /// <summary>Gets or sets MANUAL or PORTAL.</summary>
    public string? AcceptanceSource { get; set; }

    /// <summary>Gets or sets when the supplier accepted on the portal.</summary>
    public DateTime? AcceptedAt { get; set; }

    /// <summary>Gets or sets the address of the electronic acceptance.</summary>
    public string? AcceptedIp { get; set; }

    /// <summary>Gets or sets the browser of the electronic acceptance.</summary>
    public string? AcceptedUserAgent { get; set; }

    /// <summary>Gets or sets the portal user who accepted.</summary>
    public Guid? AcceptedPortalAccessId { get; set; }

    /// <summary>Gets or sets who accepted.</summary>
    public string? AcceptedByLabel { get; set; }

    /// <summary>Gets or sets who submitted.</summary>
    public Guid? SubmittedBy { get; set; }

    /// <summary>Gets or sets when it was submitted.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets who approved or rejected.</summary>
    public Guid? DecidedBy { get; set; }

    /// <summary>Gets or sets when it was decided.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets why it was rejected, suspended or terminated.</summary>
    public string? StatusReason { get; set; }

    /// <summary>Gets or sets the end of the last scheduled period.</summary>
    public DateOnly? LastPeriodTo { get; set; }

    /// <summary>Gets or sets the next scheduled run.</summary>
    public DateOnly? NextRunOn { get; set; }

    /// <summary>Gets or sets the last scheduled run.</summary>
    public DateTime? LastRunAt { get; set; }

    /// <summary>Gets or sets the internal notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Assigns the company.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
