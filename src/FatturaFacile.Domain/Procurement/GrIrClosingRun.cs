// <copyright file="GrIrClosingRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The month-end closing of GR/IR of a tenant (table "grir_closing_runs"): the goods received not invoiced at the period end
/// are accrued and the accrual is reversed on the first day of the next period. One closing per tenant and period.
/// The accrual and its reversal are booked in the general ledger; the run keeps the ids of both entries.
/// </summary>
/// <param name="periodKey">The period, as "yyyy-MM".</param>
/// <param name="periodEnd">The last day of the period.</param>
/// <param name="currency">The accounting currency.</param>
public sealed class GrIrClosingRun(string periodKey, DateOnly periodEnd, string currency)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the period, as "yyyy-MM".
    /// </summary>
    public string PeriodKey { get; } = CatalogText.Required(periodKey, 255, nameof(periodKey));

    /// <summary>
    /// Gets the last day of the period.
    /// </summary>
    public DateOnly PeriodEnd { get; } = periodEnd;

    /// <summary>
    /// Gets the status of the closing (see <see cref="GrIrClosingStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = GrIrClosingStatuses.NoAccrual;

    /// <summary>
    /// Gets the status of the reversal.
    /// </summary>
    public string ReversalStatus { get; private set; } = GrIrClosingStatuses.ReversalNotRequired;

    /// <summary>
    /// Gets the day the accrual is reversed.
    /// </summary>
    public DateOnly ReversalDate { get; private set; } = periodEnd.AddDays(1);

    /// <summary>
    /// Gets the accounting standard of the accounts.
    /// </summary>
    public string AccountingStandard { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the clearing account code.
    /// </summary>
    public string ClearingAccountCode { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the accrued liability account code.
    /// </summary>
    public string AccruedAccountCode { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the accounting currency.
    /// </summary>
    public string Currency { get; } = CatalogText.Required(currency, 10, nameof(currency));

    /// <summary>
    /// Gets the accrued total in the accounting currency.
    /// </summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>
    /// Gets the number of accrued lines.
    /// </summary>
    public int LineCount { get; private set; }

    /// <summary>
    /// Gets the journal entry of the accrual, or <see langword="null"/> when nothing was accrued.
    /// </summary>
    public Guid? JournalEntryId { get; private set; }

    /// <summary>
    /// Gets the journal entry of the reversal, or <see langword="null"/> until the accrual is reversed.
    /// </summary>
    public Guid? ReversalJournalEntryId { get; private set; }

    /// <summary>
    /// Gets the moment the closing was posted.
    /// </summary>
    public DateTime? PostedAt { get; private set; }

    /// <summary>
    /// Gets the moment the accrual was reversed.
    /// </summary>
    public DateTime? ReversedAt { get; private set; }

    /// <summary>
    /// Gets the user who ran the closing.
    /// </summary>
    public Guid? RunBy { get; private set; }

    /// <summary>
    /// Gets the user who reversed the accrual.
    /// </summary>
    public Guid? ReversedBy { get; private set; }

    /// <summary>
    /// Gets the reason of the reversal.
    /// </summary>
    public string? ReversalReason { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the outcome of the closing: posted with a pending reversal when something is accrued, otherwise no accrual.
    /// </summary>
    /// <param name="accounts">The accounting standard, the clearing and the accrued account codes.</param>
    /// <param name="total">The accrued total.</param>
    /// <param name="lineCount">The number of accrued lines.</param>
    /// <param name="postedAt">The moment of the closing.</param>
    /// <param name="runBy">The user who runs it.</param>
    public void Close((string Standard, string ClearingCode, string AccruedCode) accounts, decimal total, int lineCount, DateTime postedAt, Guid? runBy)
    {
        var accrues = total > 0m;
        Status = accrues ? GrIrClosingStatuses.Posted : GrIrClosingStatuses.NoAccrual;
        ReversalStatus = accrues ? GrIrClosingStatuses.ReversalPending : GrIrClosingStatuses.ReversalNotRequired;
        AccountingStandard = accounts.Standard;
        ClearingAccountCode = accounts.ClearingCode;
        AccruedAccountCode = accounts.AccruedCode;
        TotalAmount = total;
        LineCount = lineCount;
        PostedAt = postedAt;
        RunBy = runBy;
    }

    /// <summary>
    /// Links the journal entry that booked the accrual.
    /// </summary>
    /// <param name="journalEntryId">The entry, or <see langword="null"/> when nothing was booked.</param>
    public void LinkJournalEntry(Guid? journalEntryId) => JournalEntryId = journalEntryId;

    /// <summary>
    /// Marks the accrual as reversed.
    /// </summary>
    /// <param name="reversalDate">The day of the reversal.</param>
    /// <param name="reason">The reason, or <see langword="null"/>.</param>
    /// <param name="reversedBy">The user who reverses it, or <see langword="null"/> for the automatic reversal.</param>
    /// <param name="reversedAt">The moment of the reversal.</param>
    /// <param name="reversalJournalEntryId">The journal entry of the reversal, or <see langword="null"/> when the accrual was never booked.</param>
    public void Reverse(DateOnly reversalDate, string? reason, Guid? reversedBy, DateTime reversedAt, Guid? reversalJournalEntryId = null)
    {
        ReversalJournalEntryId = reversalJournalEntryId;
        Status = GrIrClosingStatuses.Reversed;
        ReversalStatus = GrIrClosingStatuses.ReversalPosted;
        ReversalDate = reversalDate;
        ReversedAt = reversedAt;
        ReversedBy = reversedBy;
        ReversalReason = CatalogText.Optional(reason, 500, nameof(reason));
    }
}
