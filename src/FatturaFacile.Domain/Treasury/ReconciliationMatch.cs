// <copyright file="ReconciliationMatch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The match of a line of a bank statement with a record of the books, table "reconciliation_matches" (Laravel "ReconciliationMatch").
/// </summary>
public sealed class ReconciliationMatch : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The match type of a line found by its payment reference.</summary>
    public const string ExactReference = "exact_ref";

    /// <summary>The match type of a line matched by a person.</summary>
    public const string Manual = "manual";

    /// <summary>The entity type of the receipt of a customer (a Ri.Ba. collection).</summary>
    public const string CustomerPayment = "customer_payment";

    /// <summary>The entity type of the payment to a supplier.</summary>
    public const string SupplierPayment = "supplier_payment";

    /// <summary>The longest entity type.</summary>
    public const int EntityTypeMaxLength = 30;

    /// <summary>
    /// Initializes a new instance of the <see cref="ReconciliationMatch"/> class.
    /// </summary>
    /// <param name="reconciliationId">The reconciliation.</param>
    /// <param name="bankStatementLineId">The line of the statement.</param>
    /// <param name="matchedEntityType">The kind of record matched (customer_payment, supplier_payment, journal_entry, bank_fee...).</param>
    /// <param name="matchedEntityId">The record matched.</param>
    /// <param name="matchType">How the match was found.</param>
    /// <param name="allocatedAmount">The part of the line the record absorbs.</param>
    /// <param name="confidenceScore">The confidence of the match, from 0 to 100.</param>
    /// <param name="reconciledBy">The user who reconciled.</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
    public ReconciliationMatch(Guid reconciliationId, Guid bankStatementLineId, string matchedEntityType, Guid matchedEntityId, string matchType, decimal allocatedAmount, decimal confidenceScore, Guid? reconciledBy)
    {
        BankReconciliationId = reconciliationId;
        BankStatementLineId = bankStatementLineId;
        MatchedEntityType = CatalogText.Required(matchedEntityType, EntityTypeMaxLength, nameof(matchedEntityType));
        MatchedEntityId = matchedEntityId;
        MatchType = CatalogText.Required(matchType, 30, nameof(matchType));
        AllocatedAmount = allocatedAmount;
        ConfidenceScore = confidenceScore;
        ReconciledBy = reconciledBy;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ReconciliationMatch"/> class for the persistence layer.
    /// </summary>
    private ReconciliationMatch()
    {
        MatchedEntityType = string.Empty;
        MatchType = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the reconciliation.</summary>
    public Guid BankReconciliationId { get; }

    /// <summary>Gets the line of the statement.</summary>
    public Guid BankStatementLineId { get; }

    /// <summary>Gets the kind of record matched.</summary>
    public string MatchedEntityType { get; }

    /// <summary>Gets the record matched.</summary>
    public Guid MatchedEntityId { get; }

    /// <summary>Gets how the match was found.</summary>
    public string MatchType { get; }

    /// <summary>Gets the part of the line the record absorbs.</summary>
    public decimal AllocatedAmount { get; }

    /// <summary>Gets the confidence of the match.</summary>
    public decimal ConfidenceScore { get; }

    /// <summary>Gets the journal entry of the match, if any.</summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>Gets the user who reconciled.</summary>
    public Guid? ReconciledBy { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Links the journal entry of the match.
    /// </summary>
    /// <param name="journalEntryId">The journal entry.</param>
    public void LinkJournalEntry(Guid? journalEntryId) => JournalEntryId = journalEntryId;
}
