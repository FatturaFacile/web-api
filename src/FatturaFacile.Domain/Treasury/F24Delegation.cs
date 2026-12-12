// <copyright file="F24Delegation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>A Modello F24 payment delegation, table "f24_delegations" (Laravel "F24Delegation").</summary>
public sealed class F24Delegation : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the account debited.</summary>
    public Guid? BankAccountId { get; set; }

    /// <summary>Gets or sets the fiscal code of the taxpayer.</summary>
    public string TaxpayerFiscalCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the surname or company name.</summary>
    public string TaxpayerName { get; set; } = string.Empty;

    /// <summary>Gets or sets the first name.</summary>
    public string? TaxpayerFirstName { get; set; }

    /// <summary>Gets or sets the birth date.</summary>
    public DateOnly? TaxpayerBirthDate { get; set; }

    /// <summary>Gets or sets the birth place.</summary>
    public string? TaxpayerBirthPlace { get; set; }

    /// <summary>Gets or sets the birth province.</summary>
    public string? TaxpayerBirthProvince { get; set; }

    /// <summary>Gets or sets the gender.</summary>
    public string? TaxpayerGender { get; set; }

    /// <summary>Gets or sets the payment date.</summary>
    public DateOnly PaymentDate { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = F24DelegationStatuses.Draft;

    /// <summary>Gets or sets the total of the debits.</summary>
    public decimal TotalDebit { get; set; }

    /// <summary>Gets or sets the total of the credits.</summary>
    public decimal TotalCredit { get; set; }

    /// <summary>Gets or sets the balance to pay.</summary>
    public decimal TotalPayable { get; set; }

    /// <summary>Gets or sets the name of the telematic file.</summary>
    public string? FileName { get; set; }

    /// <summary>Gets or sets the telematic file.</summary>
    public string? FileContent { get; set; }

    /// <summary>Gets or sets the SHA-256 of the telematic file.</summary>
    public string? FileHash { get; set; }

    /// <summary>Gets or sets the moment of the last clean validation.</summary>
    public DateTime? ValidatedAt { get; set; }

    /// <summary>Gets or sets the moment the file was generated.</summary>
    public DateTime? GeneratedAt { get; set; }

    /// <summary>Gets or sets a value indicating whether the compliance visto is there.</summary>
    public bool HasComplianceVisto { get; set; }

    /// <summary>Gets or sets the export format.</summary>
    public string? ExportFormat { get; set; }

    /// <summary>Gets or sets the name of the Entratel flow.</summary>
    public string? EntratelFileName { get; set; }

    /// <summary>Gets or sets the Entratel flow.</summary>
    public string? EntratelContent { get; set; }

    /// <summary>Gets or sets the SHA-256 of the Entratel flow.</summary>
    public string? EntratelHash { get; set; }

    /// <summary>Gets or sets the moment of the export.</summary>
    public DateTime? ExportedAt { get; set; }

    /// <summary>Gets or sets the moment of the submission.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets the reference of the submission.</summary>
    public string? SubmissionReference { get; set; }

    /// <summary>Gets or sets the moment of the settlement.</summary>
    public DateTime? SettledAt { get; set; }

    /// <summary>Gets or sets the moment of the rejection.</summary>
    public DateTime? RejectedAt { get; set; }

    /// <summary>Gets or sets the reason of the rejection.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets the date of the quietanza.</summary>
    public DateOnly? QuietanzaDate { get; set; }

    /// <summary>Gets or sets the protocol of the quietanza.</summary>
    public string? QuietanzaProtocol { get; set; }

    /// <summary>Gets or sets the bank reference of the quietanza.</summary>
    public string? QuietanzaBankReference { get; set; }

    /// <summary>Gets or sets the name of the receipt.</summary>
    public string? QuietanzaFileName { get; set; }

    /// <summary>Gets or sets the stored receipt.</summary>
    public string? QuietanzaFilePath { get; set; }

    /// <summary>Gets or sets the journal of the settlement.</summary>
    public Guid? SettlementJournalId { get; set; }

    /// <summary>Gets or sets the journal of the compensation.</summary>
    public Guid? CompensationJournalId { get; set; }

    /// <summary>Gets or sets who registered the quietanza.</summary>
    public Guid? SettledBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
