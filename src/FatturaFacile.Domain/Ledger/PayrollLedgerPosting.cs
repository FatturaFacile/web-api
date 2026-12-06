// <copyright file="PayrollLedgerPosting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// The state of a payroll run towards the ledger (Laravel "PayrollLedgerPosting", table "payroll_ledger_postings"). It keeps what the
/// closing event of the run said, so a run that could not be posted can be posted later without touching the payroll.
/// </summary>
/// <param name="payrollRunId">The payroll run.</param>
/// <param name="runDate">The date the run is posted on.</param>
/// <param name="currency">The currency of the run.</param>
/// <param name="payload">The facts of the run as JSON: year, month, totals, amounts by wage type code.</param>
public sealed class PayrollLedgerPosting(Guid payrollRunId, DateOnly runDate, string currency, string payload) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the payroll run.
    /// </summary>
    public Guid PayrollRunId { get; } = payrollRunId;

    /// <summary>
    /// Gets the status (see <see cref="PayrollPostingStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = PayrollPostingStatuses.Pending;

    /// <summary>
    /// Gets the date the run is posted on.
    /// </summary>
    public DateOnly RunDate { get; } = runDate;

    /// <summary>
    /// Gets the currency of the run.
    /// </summary>
    public string Currency { get; } = currency;

    /// <summary>
    /// Gets the facts of the run as JSON.
    /// </summary>
    public string Payload { get; } = payload;

    /// <summary>
    /// Gets the entry of the run, once posted.
    /// </summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>
    /// Gets the reason the last attempt to post or reverse the run was refused.
    /// </summary>
    public string? LastError { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records that the run is posted.
    /// </summary>
    /// <param name="journalEntryId">The entry of the run.</param>
    public void MarkPosted(Guid journalEntryId)
    {
        Status = PayrollPostingStatuses.Posted;
        JournalEntryId = journalEntryId;
        LastError = null;
    }

    /// <summary>
    /// Records that the posting of the run was reversed.
    /// </summary>
    public void MarkReversed()
    {
        Status = PayrollPostingStatuses.Reversed;
        LastError = null;
    }

    /// <summary>
    /// Keeps the reason the last attempt was refused.
    /// </summary>
    /// <param name="reason">The reason.</param>
    public void Remember(string reason) => LastError = reason;
}
