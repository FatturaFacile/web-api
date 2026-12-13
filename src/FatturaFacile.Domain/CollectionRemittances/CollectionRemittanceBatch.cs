// <copyright file="CollectionRemittanceBatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>
/// A remittance of receivables to a bank or a factor, the Laravel table "collection_remittance_batches".
/// </summary>
public sealed class CollectionRemittanceBatch : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the bank account.</summary>
    public Guid CompanyBankAccountId { get; set; }

    /// <summary>Gets or sets the drawn credit line.</summary>
    public Guid? BankCreditLineId { get; set; }

    /// <summary>Gets or sets the progressive number.</summary>
    public int BatchNumber { get; set; }

    /// <summary>Gets or sets the day of the remittance.</summary>
    public DateOnly RemittanceDate { get; set; }

    /// <summary>Gets or sets the day of the execution.</summary>
    public DateOnly ExecutionDate { get; set; }

    /// <summary>Gets or sets the type, one of <see cref="CollectionBatchTypes"/>.</summary>
    public string BatchType { get; set; } = CollectionBatchTypes.CbiRiba;

    /// <summary>Gets or sets the accounting mode, one of <see cref="AccountingModes"/>.</summary>
    public string AccountingMode { get; set; } = AccountingModes.AfterCollection;

    /// <summary>Gets or sets the status, one of <see cref="CollectionBatchStatuses"/>.</summary>
    public string Status { get; set; } = CollectionBatchStatuses.Draft;

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the total of the items.</summary>
    public decimal TotalAmount { get; set; }

    /// <summary>Gets or sets the advanced share.</summary>
    public decimal AdvancePercentage { get; set; }

    /// <summary>Gets or sets the advanced amount.</summary>
    public decimal AdvanceAmount { get; set; }

    /// <summary>Gets or sets the amount drawn on the credit line.</summary>
    public decimal CreditLineLimitUsed { get; set; }

    /// <summary>Gets or sets the estimated interest.</summary>
    public decimal AccruedInterestEstimate { get; set; }

    /// <summary>Gets or sets the commission.</summary>
    public decimal CommissionAmount { get; set; }

    /// <summary>Gets or sets the days of grace after the due date.</summary>
    public int GraceDays { get; set; } = 5;

    /// <summary>Gets or sets the creditor identifier frozen at the creation.</summary>
    public string? CreditorIdentifier { get; set; }

    /// <summary>Gets or sets the SIA code frozen at the creation.</summary>
    public string? SiaCode { get; set; }

    /// <summary>Gets or sets the name of the factor.</summary>
    public string? FactorName { get; set; }

    /// <summary>Gets or sets the IBAN of the factor.</summary>
    public string? FactorIban { get; set; }

    /// <summary>Gets or sets the pain.008 version.</summary>
    public string? Pain008Version { get; set; }

    /// <summary>Gets or sets the storage path of the bank file.</summary>
    public string? GeneratedFilePath { get; set; }

    /// <summary>Gets or sets the name of the bank file.</summary>
    public string? GeneratedFileName { get; set; }

    /// <summary>Gets or sets the SHA-256 of the bank file.</summary>
    public string? GeneratedFileSha256 { get; set; }

    /// <summary>Gets or sets the storage path of the Assifact file.</summary>
    public string? AssifactXmlFilePath { get; set; }

    /// <summary>Gets or sets the storage path of the FatturaPA cession notice.</summary>
    public string? FatturapaCessionXmlPath { get; set; }

    /// <summary>Gets or sets the storage path of the cession bordereau.</summary>
    public string? CessionBordereauPath { get; set; }

    /// <summary>Gets or sets the journal entry of the presentation.</summary>
    public Guid? PresentationJournalEntryId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
