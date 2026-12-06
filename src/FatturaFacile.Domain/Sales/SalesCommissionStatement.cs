// <copyright file="SalesCommissionStatement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The commission statement of a sales representative for a period (table "sales_commission_statements"). It starts as a
/// draft, is approved (the accrual then waits for or reaches the ledger) and is finally paid.
/// </summary>
public sealed class SalesCommissionStatement : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a statement being prepared.
    /// </summary>
    public const string StatusDraft = "draft";

    /// <summary>
    /// The status of an approved statement.
    /// </summary>
    public const string StatusApproved = "approved";

    /// <summary>
    /// The status of a paid statement.
    /// </summary>
    public const string StatusPaid = "paid";

    /// <summary>
    /// The ledger status of a statement that was not approved yet.
    /// </summary>
    public const string LedgerNotPosted = "not_posted";

    /// <summary>
    /// The ledger status of an approved statement that waits to be accrued in the ledger.
    /// </summary>
    public const string LedgerPending = "pending";

    /// <summary>
    /// The ledger status of a statement accrued in the ledger.
    /// </summary>
    public const string LedgerPosted = "posted";

    /// <summary>
    /// The code of the refusal to approve a statement that is not a draft.
    /// </summary>
    public const string NotDraftCode = "commission_statement_not_draft";

    /// <summary>
    /// The code of the refusal to pay a statement that is not approved.
    /// </summary>
    public const string NotApprovedCode = "commission_statement_not_approved";

    /// <summary>
    /// The code of the refusal to post a statement that does not wait for the ledger.
    /// </summary>
    public const string NotPendingCode = "commission_statement_not_pending";

    /// <summary>
    /// The code of the refusal of the ledger to accrue a statement.
    /// </summary>
    public const string PostingRefusedCode = "commission_posting_refused";

    /// <summary>
    /// Initializes a new instance of the <see cref="SalesCommissionStatement"/> class, as a draft.
    /// </summary>
    /// <param name="salesRepresentativeId">The representative the statement is for.</param>
    /// <param name="periodStart">The first day of the period.</param>
    /// <param name="periodEnd">The last day of the period.</param>
    /// <param name="currency">The accounting currency of the tenant.</param>
    /// <param name="totalBase">The total of the bases of the commissions.</param>
    /// <param name="totalCommission">The total of the commissions.</param>
    public SalesCommissionStatement(Guid salesRepresentativeId, DateOnly periodStart, DateOnly periodEnd, string currency, decimal totalBase, decimal totalCommission)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(currency);
        SalesRepresentativeId = salesRepresentativeId;
        PeriodStart = periodStart;
        PeriodEnd = periodEnd;
        Currency = currency;
        TotalBase = totalBase;
        TotalCommission = totalCommission;
        Status = StatusDraft;
        LedgerStatus = LedgerNotPosted;
    }

    private SalesCommissionStatement()
    {
        Currency = string.Empty;
        Status = StatusDraft;
        LedgerStatus = LedgerNotPosted;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the representative the statement is for.
    /// </summary>
    public Guid SalesRepresentativeId { get; }

    /// <summary>
    /// Gets the first day of the period.
    /// </summary>
    public DateOnly PeriodStart { get; }

    /// <summary>
    /// Gets the last day of the period.
    /// </summary>
    public DateOnly PeriodEnd { get; }

    /// <summary>
    /// Gets the accounting currency of the statement.
    /// </summary>
    public string Currency { get; }

    /// <summary>
    /// Gets the total of the bases of the commissions.
    /// </summary>
    public decimal TotalBase { get; }

    /// <summary>
    /// Gets the total of the commissions.
    /// </summary>
    public decimal TotalCommission { get; }

    /// <summary>
    /// Gets the status (see <see cref="StatusDraft"/>).
    /// </summary>
    public string Status { get; private set; }

    /// <summary>
    /// Gets the user who approved the statement.
    /// </summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets the time the statement was approved.
    /// </summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>
    /// Gets the time the statement was paid.
    /// </summary>
    public DateTime? PaidAt { get; private set; }

    /// <summary>
    /// Gets the ledger status (see <see cref="LedgerNotPosted"/>).
    /// </summary>
    public string LedgerStatus { get; private set; }

    /// <summary>
    /// Gets the journal entry the accrual booked, when the ledger booked one.
    /// </summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>
    /// Gets the reason the ledger refused the accrual, while the statement waits for it.
    /// </summary>
    public string? LedgerError { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the statement waits to be accrued in the ledger.
    /// </summary>
    public bool IsPendingPosting => string.Equals(LedgerStatus, LedgerPending, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Approves a draft: the accrual in the ledger is now pending.
    /// </summary>
    /// <param name="by">The user who approves.</param>
    /// <param name="at">The time of the approval.</param>
    /// <exception cref="BusinessRuleViolationException">The statement is not a draft.</exception>
    public void Approve(Guid? by, DateTime at)
    {
        if (!string.Equals(Status, StatusDraft, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException(NotDraftCode, "Only a draft statement can be approved.");
        }

        Status = StatusApproved;
        ApprovedBy = by;
        ApprovedAt = at;
        LedgerStatus = LedgerPending;
    }

    /// <summary>
    /// Records that the statement was paid.
    /// </summary>
    /// <param name="at">The time of the payment.</param>
    /// <exception cref="BusinessRuleViolationException">The statement is not approved.</exception>
    public void MarkPaid(DateTime at)
    {
        if (!string.Equals(Status, StatusApproved, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException(NotApprovedCode, "Only an approved statement can be paid.");
        }

        Status = StatusPaid;
        PaidAt = at;
    }

    /// <summary>
    /// Requires that the statement waits for the ledger.
    /// </summary>
    /// <exception cref="BusinessRuleViolationException">The ledger status is not pending.</exception>
    public void EnsurePendingPosting()
    {
        if (!IsPendingPosting)
        {
            throw new BusinessRuleViolationException(NotPendingCode, "The statement is not waiting to be posted.");
        }
    }

    /// <summary>
    /// Records that the ledger accrued the statement.
    /// </summary>
    /// <param name="journalEntryId">The journal entry the ledger booked, or <see langword="null"/> when it booked none.</param>
    public void MarkPosted(Guid? journalEntryId)
    {
        LedgerStatus = LedgerPosted;
        JournalEntryId = journalEntryId;
        LedgerError = null;
    }

    /// <summary>
    /// Records why the ledger refused the accrual; the statement keeps waiting.
    /// </summary>
    /// <param name="reason">The reason of the refusal.</param>
    public void RecordLedgerError(string reason)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        LedgerError = reason;
    }
}
