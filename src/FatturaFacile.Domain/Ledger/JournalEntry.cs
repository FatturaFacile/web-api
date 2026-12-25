// <copyright file="JournalEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A journal of the general ledger (Laravel "JournalEntry", table "journal_entries"): a balanced set of lines in one fiscal period and
/// one book. A journal is a draft, waits for the approval of a second person, is posted (and from then on has its progressive libro
/// giornale number), is reversed by a storno entry or is rejected. The lines are <see cref="JournalLine"/> rows.
/// </summary>
/// <param name="fiscalPeriodId">The fiscal period.</param>
/// <param name="entryNumber">The entry number.</param>
/// <param name="postingDate">The posting date.</param>
/// <param name="documentDate">The document date.</param>
/// <param name="description">The description.</param>
/// <param name="ledgerType">The ledger type.</param>
/// <param name="journalType">The journal type.</param>
public sealed class JournalEntry(
    Guid fiscalPeriodId,
    string entryNumber,
    DateOnly postingDate,
    DateOnly documentDate,
    string description,
    string ledgerType,
    string journalType) : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity, IBranchDocument
{
    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the company.
    /// </summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the batch the journal belongs to, if any.
    /// </summary>
    public Guid? BatchId { get; private set; }

    /// <inheritdoc/>
    public Guid? BranchId { get; private set; }

    /// <summary>
    /// Gets the fiscal period of the journal.
    /// </summary>
    public Guid FiscalPeriodId { get; } = fiscalPeriodId;

    /// <summary>
    /// Gets the fiscal year of the journal, known once the libro giornale number is assigned.
    /// </summary>
    public Guid? FiscalYearId { get; private set; }

    /// <summary>
    /// Gets the entry number.
    /// </summary>
    public string EntryNumber { get; } = CatalogText.Required(entryNumber, JournalTypes.EntryNumberMaxLength, nameof(entryNumber));

    /// <summary>
    /// Gets the progressive libro giornale number of the fiscal year, assigned when the journal is posted.
    /// </summary>
    public int? JournalNumber { get; private set; }

    /// <summary>
    /// Gets the posting date.
    /// </summary>
    public DateOnly PostingDate { get; } = postingDate;

    /// <summary>
    /// Gets the document date.
    /// </summary>
    public DateOnly DocumentDate { get; } = documentDate;

    /// <summary>
    /// Gets the book of the journal ("statutory", "tax", "ifrs" or "management").
    /// </summary>
    public string LedgerType { get; } = CatalogText.Required(ledgerType, JournalTypes.ClassifierMaxLength, nameof(ledgerType));

    /// <summary>
    /// Gets the journal type.
    /// </summary>
    public string JournalType { get; } = CatalogText.Required(journalType, JournalTypes.ClassifierMaxLength, nameof(journalType));

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string Description { get; } = CatalogText.Required(description, JournalTypes.DescriptionMaxLength, nameof(description));

    /// <summary>
    /// Gets the type of the document that originated the journal.
    /// </summary>
    public string? SourceDocumentType { get; private set; }

    /// <summary>
    /// Gets the document that originated the journal.
    /// </summary>
    public Guid? SourceDocumentId { get; private set; }

    /// <summary>
    /// Gets the number of the document that originated the journal.
    /// </summary>
    public string? DocumentNumber { get; private set; }

    /// <summary>
    /// Gets the workflow instance that approved the journal, if any.
    /// </summary>
    public Guid? WorkflowInstanceId { get; private set; }

    /// <summary>
    /// Gets the recurring journal that posted this journal, if any.
    /// </summary>
    public Guid? RecurringJournalId { get; private set; }

    /// <summary>
    /// Gets the status, see <see cref="JournalStatuses"/>.
    /// </summary>
    public string Status { get; private set; } = JournalStatuses.Draft;

    /// <summary>
    /// Gets the total of the debit side in the accounting currency.
    /// </summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>
    /// Gets the instant the journal was posted.
    /// </summary>
    public DateTime? PostedAt { get; private set; }

    /// <summary>
    /// Gets the user who posted the journal.
    /// </summary>
    public Guid? PostedBy { get; private set; }

    /// <summary>
    /// Gets the date the journal is reversed on automatically, if any.
    /// </summary>
    public DateOnly? AutoReverseOn { get; private set; }

    /// <summary>
    /// Gets the date of the reversal of the journal.
    /// </summary>
    public DateOnly? ReversalDate { get; private set; }

    /// <summary>
    /// Gets the storno entry that reverses this journal, or the journal this entry reverses (a reversing entry points back to its original).
    /// </summary>
    public Guid? ReversalJournalEntryId { get; private set; }

    /// <summary>
    /// Gets the instant the journal was reversed.
    /// </summary>
    public DateTime? ReversedAt { get; private set; }

    /// <summary>
    /// Gets the user who reversed the journal.
    /// </summary>
    public Guid? ReversedBy { get; private set; }

    /// <summary>
    /// Gets the instant the journal was sent to approval.
    /// </summary>
    public DateTime? SubmittedAt { get; private set; }

    /// <summary>
    /// Gets the user who sent the journal to approval.
    /// </summary>
    public Guid? SubmittedBy { get; private set; }

    /// <summary>
    /// Gets the instant the journal was approved.
    /// </summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>
    /// Gets the user who approved the journal.
    /// </summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets the instant the journal was rejected.
    /// </summary>
    public DateTime? RejectedAt { get; private set; }

    /// <summary>
    /// Gets the user who rejected the journal.
    /// </summary>
    public Guid? RejectedBy { get; private set; }

    /// <summary>
    /// Gets the reason of the rejection.
    /// </summary>
    public string? RejectionReason { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the external fiduciary verified the journal (set by the fiduciary portal).
    /// </summary>
    public bool FiduciaryVerified { get; private set; }

    /// <summary>
    /// Gets the instant of the fiduciary verification.
    /// </summary>
    public DateTime? FiduciaryVerifiedAt { get; private set; }

    /// <summary>
    /// Gets the fiduciary who verified the journal.
    /// </summary>
    public Guid? FiduciaryVerifiedBy { get; private set; }

    /// <summary>
    /// Gets the note of the fiduciary verification.
    /// </summary>
    public string? FiduciaryVerificationNote { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the journal is posted.
    /// </summary>
    public bool IsPosted => string.Equals(Status, JournalStatuses.Posted, StringComparison.Ordinal);

    /// <summary>
    /// Gets a value indicating whether the journal is a draft.
    /// </summary>
    public bool IsDraft => string.Equals(Status, JournalStatuses.Draft, StringComparison.Ordinal);

    /// <summary>
    /// Gets a value indicating whether the journal waits for approval.
    /// </summary>
    public bool IsPendingApproval => string.Equals(Status, JournalStatuses.PendingApproval, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <inheritdoc/>
    public void AssignBranch(Guid? branchId) => BranchId = branchId;

    /// <summary>
    /// Sets the references to the document that originated the journal and to its batch.
    /// </summary>
    /// <param name="sourceType">The source document type.</param>
    /// <param name="sourceId">The source document.</param>
    /// <param name="documentNumber">The number of the source document.</param>
    /// <param name="batchId">The batch.</param>
    /// <param name="recurringJournalId">The recurring journal.</param>
    /// <param name="workflowInstanceId">The workflow instance.</param>
    public void LinkSource(string? sourceType, Guid? sourceId, string? documentNumber, Guid? batchId, Guid? recurringJournalId, Guid? workflowInstanceId)
    {
        SourceDocumentType = CatalogText.Optional(sourceType, JournalTypes.SourceTypeMaxLength, nameof(sourceType));
        SourceDocumentId = sourceId;
        DocumentNumber = CatalogText.Optional(documentNumber, JournalTypes.EntryNumberMaxLength, nameof(documentNumber));
        BatchId = batchId;
        RecurringJournalId = recurringJournalId;
        WorkflowInstanceId = workflowInstanceId;
    }

    /// <summary>
    /// Sets the date the journal is reversed on automatically.
    /// </summary>
    /// <param name="date">The date, or <see langword="null"/> for none.</param>
    public void ScheduleReversal(DateOnly? date) => AutoReverseOn = date;

    /// <summary>
    /// Records the verification of the external fiduciary (set by the fiduciary portal).
    /// </summary>
    /// <param name="verified">Whether the journal is verified.</param>
    /// <param name="at">The instant of the verification.</param>
    /// <param name="by">The fiduciary.</param>
    /// <param name="note">The note of the verification.</param>
    public void RecordFiduciaryVerification(bool verified, DateTime? at, Guid? by, string? note)
    {
        FiduciaryVerified = verified;
        FiduciaryVerifiedAt = at;
        FiduciaryVerifiedBy = by;
        FiduciaryVerificationNote = note;
    }

    /// <summary>
    /// Sets the total of the debit side.
    /// </summary>
    /// <param name="total">The total in the accounting currency.</param>
    public void SetTotal(decimal total) => TotalAmount = total;

    /// <summary>
    /// Puts the journal in a status without posting it: a draft or a journal waiting for approval.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <exception cref="ArgumentException">The status is neither a draft nor waiting for approval.</exception>
    public void Hold(string status)
    {
        if (!string.Equals(status, JournalStatuses.Draft, StringComparison.Ordinal) && !string.Equals(status, JournalStatuses.PendingApproval, StringComparison.Ordinal))
        {
            throw new ArgumentException("A held journal is a draft or waits for approval.", nameof(status));
        }

        Status = status;
    }

    /// <summary>
    /// Assigns the progressive libro giornale number of the fiscal year (only once).
    /// </summary>
    /// <param name="fiscalYearId">The fiscal year.</param>
    /// <param name="number">The number.</param>
    public void AssignNumber(Guid fiscalYearId, int number)
    {
        if (JournalNumber is not null)
        {
            return;
        }

        FiscalYearId = fiscalYearId;
        JournalNumber = number;
    }

    /// <summary>
    /// Posts the journal.
    /// </summary>
    /// <param name="at">The instant.</param>
    /// <param name="by">The user.</param>
    public void Post(DateTime at, Guid? by)
    {
        Status = JournalStatuses.Posted;
        PostedAt = at;
        PostedBy = by;
    }

    /// <summary>
    /// Sends the journal to approval: it waits for a second person.
    /// </summary>
    /// <param name="at">The instant.</param>
    /// <param name="by">The user.</param>
    public void Submit(DateTime at, Guid by)
    {
        Status = JournalStatuses.PendingApproval;
        SubmittedAt = at;
        SubmittedBy = by;
        RejectedAt = null;
        RejectedBy = null;
        RejectionReason = null;
    }

    /// <summary>
    /// Records that the journal was sent to approval when it was saved (the status is already pending approval).
    /// </summary>
    /// <param name="at">The instant.</param>
    /// <param name="by">The user.</param>
    public void RecordSubmission(DateTime at, Guid? by)
    {
        SubmittedAt = at;
        SubmittedBy = by;
    }

    /// <summary>
    /// Records the approval of the journal (the posting follows).
    /// </summary>
    /// <param name="at">The instant.</param>
    /// <param name="by">The approver.</param>
    public void Approve(DateTime at, Guid by)
    {
        ApprovedAt = at;
        ApprovedBy = by;
    }

    /// <summary>
    /// Rejects the journal; it stays for the audit trail and is never posted.
    /// </summary>
    /// <param name="at">The instant.</param>
    /// <param name="by">The user.</param>
    /// <param name="reason">The reason.</param>
    public void Reject(DateTime at, Guid by, string reason)
    {
        Status = JournalStatuses.Rejected;
        RejectedAt = at;
        RejectedBy = by;
        RejectionReason = CatalogText.Required(reason, JournalTypes.DescriptionMaxLength, nameof(reason));
    }

    /// <summary>
    /// Marks this entry as the reversal (storno) of another journal.
    /// </summary>
    /// <param name="originalId">The reversed journal.</param>
    public void ReverseOf(Guid originalId) => ReversalJournalEntryId = originalId;

    /// <summary>
    /// Marks the journal as reversed by a storno entry.
    /// </summary>
    /// <param name="date">The date of the reversal.</param>
    /// <param name="reversalId">The storno entry.</param>
    /// <param name="at">The instant.</param>
    /// <param name="by">The user.</param>
    public void MarkReversed(DateOnly date, Guid reversalId, DateTime at, Guid? by)
    {
        Status = JournalStatuses.Reversed;
        ReversalDate = date;
        ReversalJournalEntryId = reversalId;
        ReversedAt = at;
        ReversedBy = by;
    }
}
