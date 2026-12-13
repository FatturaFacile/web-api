// <copyright file="DirectDebitMandate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>
/// A direct debit mandate of a customer (SEPA SDD Core / B2B, LSV+, BDD), the Laravel table "direct_debit_mandates". The treasury SDD
/// mandates are a different register: they are signed and SEPA only.
/// </summary>
public sealed class DirectDebitMandate : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the debtor customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the creditor account, or <see langword="null"/> for every account.</summary>
    public Guid? CompanyBankAccountId { get; set; }

    /// <summary>Gets or sets the scheme, one of <see cref="MandateSchemes"/>.</summary>
    public string SchemeType { get; set; } = MandateSchemes.SepaCore;

    /// <summary>Gets or sets the unique mandate reference (UMR).</summary>
    public string UniqueMandateReference { get; set; } = string.Empty;

    /// <summary>Gets or sets the identifier of the creditor.</summary>
    public string CreditorIdentifier { get; set; } = string.Empty;

    /// <summary>Gets or sets the IBAN of the debtor.</summary>
    public string DebtorIban { get; set; } = string.Empty;

    /// <summary>Gets or sets the BIC of the debtor bank.</summary>
    public string? DebtorBic { get; set; }

    /// <summary>Gets or sets the name of the debtor.</summary>
    public string DebtorName { get; set; } = string.Empty;

    /// <summary>Gets or sets the address of the debtor.</summary>
    public string? DebtorAddress { get; set; }

    /// <summary>Gets or sets the sequence type of the next collection, one of <see cref="MandateSequenceTypes"/>.</summary>
    public string SequenceType { get; set; } = MandateSequenceTypes.First;

    /// <summary>Gets or sets the status, one of <see cref="MandateStatuses"/>.</summary>
    public string Status { get; set; } = MandateStatuses.Draft;

    /// <summary>Gets or sets the signature day.</summary>
    public DateOnly? SignedAt { get; set; }

    /// <summary>Gets or sets the storage path of the signed document.</summary>
    public string? SignedMandateDocumentPath { get; set; }

    /// <summary>Gets or sets the SHA-256 of the signed document.</summary>
    public string? SignedMandateDocumentSha256 { get; set; }

    /// <summary>Gets or sets the revocation time.</summary>
    public DateTime? RevokedAt { get; set; }

    /// <summary>Gets or sets the reason of the revocation.</summary>
    public string? RevocationReason { get; set; }

    /// <summary>Gets or sets the day of the last collection.</summary>
    public DateOnly? LastCollectionDate { get; set; }

    /// <summary>Gets or sets the numeric prefix of the QR references.</summary>
    public string? EsrQrrReferencePrefix { get; set; }

    /// <summary>Gets or sets a value indicating whether the debtor bank registered the mandate (SDD B2B).</summary>
    public bool BankMandateRegistered { get; set; }

    /// <summary>Gets or sets a value indicating whether the debtor is a business.</summary>
    public bool DebtorIsBusiness { get; set; }

    /// <summary>Gets or sets a value indicating whether the debtor moved to the eBill direct debit.</summary>
    public bool EbillDirectDebitActive { get; set; }

    /// <summary>Gets or sets the progress of the move to eBill.</summary>
    public string? EbillTransitionStatus { get; set; }

    /// <summary>Gets a value indicating whether a remittance can collect with the mandate.</summary>
    public bool IsCollectable => string.Equals(Status, MandateStatuses.Active, StringComparison.Ordinal) && !EbillDirectDebitActive;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
