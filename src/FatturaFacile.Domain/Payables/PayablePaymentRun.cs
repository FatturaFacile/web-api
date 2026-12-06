// <copyright file="PayablePaymentRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// A payment run (table "ap_payment_runs", the "batch" of the web client): the open items proposed for payment on one execution
/// date, the credit notes offset against them, the cash discount taken and the transfers grouped by creditor IBAN. It needs
/// the approval of a second person (the CFO) before it can be executed.
/// </summary>
/// <param name="runNumber">The number of the run.</param>
/// <param name="currency">The ISO 4217 currency of the run.</param>
/// <param name="cutoffDate">The cutoff date of the proposal.</param>
/// <param name="executionDate">The date the transfers are made.</param>
public sealed class PayablePaymentRun(string runNumber, string currency, DateOnly cutoffDate, DateOnly executionDate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the number of the run.
    /// </summary>
    public string RunNumber { get; } = runNumber;

    /// <summary>
    /// Gets the status (see <see cref="PaymentRunStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = PaymentRunStatuses.Draft;

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; } = currency;

    /// <summary>
    /// Gets the cutoff date.
    /// </summary>
    public DateOnly CutoffDate { get; } = cutoffDate;

    /// <summary>
    /// Gets the execution date.
    /// </summary>
    public DateOnly ExecutionDate { get; } = executionDate;

    /// <summary>
    /// Gets the bank account the run is paid from.
    /// </summary>
    public Guid? BankAccountId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the cash discount is taken.
    /// </summary>
    public bool IncludeSkonto { get; private set; } = true;

    /// <summary>
    /// Gets a value indicating whether supplier credit notes are offset.
    /// </summary>
    public bool NetCreditNotes { get; private set; } = true;

    /// <summary>
    /// Gets the suppliers the run was restricted to, as a JSON array of identifiers.
    /// </summary>
    public string? SupplierIds { get; private set; }

    /// <summary>
    /// Gets the sum of the open amounts of the invoices.
    /// </summary>
    public decimal DebitTotal { get; private set; }

    /// <summary>
    /// Gets the credit notes offset.
    /// </summary>
    public decimal CreditNettedTotal { get; private set; }

    /// <summary>
    /// Gets the cash discount taken.
    /// </summary>
    public decimal SkontoTotal { get; private set; }

    /// <summary>
    /// Gets the cash to transfer.
    /// </summary>
    public decimal NetTotal { get; private set; }

    /// <summary>
    /// Gets the number of rows (invoices and credit notes).
    /// </summary>
    public int ItemsCount { get; private set; }

    /// <summary>
    /// Gets the number of transfers.
    /// </summary>
    public int TransfersCount { get; private set; }

    /// <summary>
    /// Gets the items left out of the run, as a JSON array.
    /// </summary>
    public string? Excluded { get; private set; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets who sent the run to the CFO.
    /// </summary>
    public Guid? SubmittedBy { get; private set; }

    /// <summary>
    /// Gets when the run was sent to the CFO.
    /// </summary>
    public DateTime? SubmittedAt { get; private set; }

    /// <summary>
    /// Gets who approved the run.
    /// </summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets when the run was approved.
    /// </summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>
    /// Gets who rejected the run.
    /// </summary>
    public Guid? RejectedBy { get; private set; }

    /// <summary>
    /// Gets when the run was rejected.
    /// </summary>
    public DateTime? RejectedAt { get; private set; }

    /// <summary>
    /// Gets why the run was rejected.
    /// </summary>
    public string? RejectionReason { get; private set; }

    /// <summary>
    /// Gets who executed the run.
    /// </summary>
    public Guid? ExecutedBy { get; private set; }

    /// <summary>
    /// Gets when the run was executed.
    /// </summary>
    public DateTime? ExecutedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the options the run was prepared with.
    /// </summary>
    /// <param name="includeSkonto">Whether the cash discount is taken.</param>
    /// <param name="netCreditNotes">Whether credit notes are offset.</param>
    /// <param name="supplierIds">The JSON array of suppliers the run was restricted to, or <see langword="null"/>.</param>
    /// <param name="bankAccountId">The bank account, or <see langword="null"/>.</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void Configure(bool includeSkonto, bool netCreditNotes, string? supplierIds, Guid? bankAccountId, string? notes)
    {
        IncludeSkonto = includeSkonto;
        NetCreditNotes = netCreditNotes;
        SupplierIds = supplierIds;
        BankAccountId = bankAccountId;
        Notes = notes;
    }

    /// <summary>
    /// Stores the totals of the plan the run holds.
    /// </summary>
    /// <param name="totals">The totals.</param>
    /// <param name="excluded">The JSON array of the items left out, or <see langword="null"/>.</param>
    public void ApplyTotals(PlanTotals totals, string? excluded)
    {
        ArgumentNullException.ThrowIfNull(totals);
        DebitTotal = totals.DebitTotal;
        CreditNettedTotal = totals.CreditNettedTotal;
        SkontoTotal = totals.SkontoTotal;
        NetTotal = totals.NetTotal;
        ItemsCount = totals.ItemsCount;
        TransfersCount = totals.TransfersCount;
        Excluded = excluded;
    }

    /// <summary>
    /// Sends the draft to the CFO.
    /// </summary>
    /// <param name="by">Who.</param>
    /// <param name="at">When.</param>
    public void Submit(Guid? by, DateTime at)
    {
        Status = PaymentRunStatuses.PendingCfoApproval;
        SubmittedBy = by;
        SubmittedAt = at;
    }

    /// <summary>
    /// Takes the run back from the CFO: it is a draft again and nobody has submitted it.
    /// </summary>
    public void Recall()
    {
        Status = PaymentRunStatuses.Draft;
        SubmittedBy = null;
        SubmittedAt = null;
    }

    /// <summary>
    /// Drops a draft whose last invoice was removed: the run is cancelled and holds nothing.
    /// </summary>
    /// <param name="excluded">The JSON array of the items left out, or <see langword="null"/>.</param>
    public void Empty(string? excluded)
    {
        Status = PaymentRunStatuses.Cancelled;
        DebitTotal = 0m;
        CreditNettedTotal = 0m;
        SkontoTotal = 0m;
        NetTotal = 0m;
        ItemsCount = 0;
        TransfersCount = 0;
        Excluded = excluded;
    }

    /// <summary>
    /// Authorizes the run.
    /// </summary>
    /// <param name="by">The approver.</param>
    /// <param name="at">When.</param>
    public void Approve(Guid by, DateTime at)
    {
        Status = PaymentRunStatuses.Authorized;
        ApprovedBy = by;
        ApprovedAt = at;
    }

    /// <summary>
    /// Refuses the run.
    /// </summary>
    /// <param name="by">The CFO.</param>
    /// <param name="at">When.</param>
    /// <param name="reason">Why.</param>
    public void Reject(Guid by, DateTime at, string reason)
    {
        Status = PaymentRunStatuses.Rejected;
        RejectedBy = by;
        RejectedAt = at;
        RejectionReason = reason;
    }

    /// <summary>
    /// Drops the run.
    /// </summary>
    /// <param name="reason">Why, appended to the notes; <see langword="null"/> leaves them as they are.</param>
    public void Cancel(string? reason)
    {
        Status = PaymentRunStatuses.Cancelled;
        if (reason is not null)
        {
            Notes = string.IsNullOrEmpty(Notes) ? reason : Notes + "\n" + reason;
        }
    }

    /// <summary>
    /// Marks the run as paid.
    /// </summary>
    /// <param name="by">Who executed it.</param>
    /// <param name="at">When.</param>
    public void Execute(Guid? by, DateTime at)
    {
        Status = PaymentRunStatuses.Executed;
        ExecutedBy = by;
        ExecutedAt = at;
    }
}
