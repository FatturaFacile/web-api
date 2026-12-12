// <copyright file="SddMandate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>A SEPA Direct Debit mandate signed by a customer (Laravel "sdd_mandates").</summary>
public sealed class SddMandate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the debtor customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the company account the collections are credited to.</summary>
    public Guid? BankAccountId { get; set; }

    /// <summary>Gets or sets the mandate reference (RUM), unique per company.</summary>
    public string MandateReference { get; set; } = string.Empty;

    /// <summary>Gets or sets the scheme.</summary>
    public string Scheme { get; set; } = SddSchemes.Core;

    /// <summary>Gets or sets the sequence mode.</summary>
    public string SequenceMode { get; set; } = SddSequenceModes.Recurrent;

    /// <summary>Gets or sets a value indicating whether the next collection is the final one.</summary>
    public bool IsFinal { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = SddMandateStatuses.Active;

    /// <summary>Gets or sets the signature day.</summary>
    public DateOnly SignatureDate { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidUntil { get; set; }

    /// <summary>Gets or sets the debtor name.</summary>
    public string DebtorName { get; set; } = string.Empty;

    /// <summary>Gets or sets the debtor IBAN.</summary>
    public string DebtorIban { get; set; } = string.Empty;

    /// <summary>Gets or sets the debtor BIC.</summary>
    public string? DebtorBic { get; set; }

    /// <summary>Gets or sets the creditor identifier.</summary>
    public string? CreditorIdentifier { get; set; }

    /// <summary>Gets or sets the days of notice before a collection.</summary>
    public int NoticeDays { get; set; } = 14;

    /// <summary>Gets or sets the number of collections submitted.</summary>
    public int CollectionsCount { get; set; }

    /// <summary>Gets or sets when the first collection was submitted (UTC).</summary>
    public DateTime? FirstSubmittedAt { get; set; }

    /// <summary>Gets or sets the day of the last collection.</summary>
    public DateOnly? LastCollectionDate { get; set; }

    /// <summary>Gets or sets the reference before the pending amendment.</summary>
    public string? PreviousMandateReference { get; set; }

    /// <summary>Gets or sets the IBAN before the pending amendment.</summary>
    public string? PreviousDebtorIban { get; set; }

    /// <summary>Gets or sets the number of amendments.</summary>
    public int AmendmentCount { get; set; }

    /// <summary>Gets or sets the alignment status with the debtor bank.</summary>
    public string SedaStatus { get; set; } = SddSedaStatuses.NotSent;

    /// <summary>Gets or sets the name of the signed document.</summary>
    public string? DocumentName { get; set; }

    /// <summary>Gets or sets the storage path of the signed document.</summary>
    public string? DocumentPath { get; set; }

    /// <summary>Gets or sets when it was suspended (UTC).</summary>
    public DateTime? SuspendedAt { get; set; }

    /// <summary>Gets or sets when it was revoked (UTC).</summary>
    public DateTime? RevokedAt { get; set; }

    /// <summary>Gets or sets why it was revoked.</summary>
    public string? RevocationReason { get; set; }

    /// <summary>Gets a value indicating whether the mandate is active or suspended.</summary>
    public bool IsInForce => string.Equals(Status, SddMandateStatuses.Active, StringComparison.Ordinal)
        || string.Equals(Status, SddMandateStatuses.Suspended, StringComparison.Ordinal);

    /// <summary>Gets the sequence type of the next collection.</summary>
    public string NextSequenceType
    {
        get
        {
            if (string.Equals(SequenceMode, SddSequenceModes.OneOff, StringComparison.Ordinal))
            {
                return SddSequenceTypes.OneOff;
            }

            var next = FirstSubmittedAt is null ? SddSequenceTypes.First : SddSequenceTypes.Recurrent;
            return IsFinal ? SddSequenceTypes.Final : next;
        }
    }

    /// <summary>Tells whether the mandate has ended: past its validity, or unused for 36 months (EPC rule).</summary>
    /// <param name="today">The day of the check.</param>
    /// <returns>The reason, or <see langword="null"/> while it is still valid.</returns>
    public string? ExpiryReason(DateOnly today)
    {
        var unused = (LastCollectionDate ?? SignatureDate).AddMonths(36) < today ? "unused_36_months" : null;
        return ValidUntil < today ? "valid_until" : unused;
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
