// <copyright file="RecurringJournalRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A run of a recurring journal (Laravel "RecurringJournalRun", table "gl_recurring_journal_runs"): the journal posted for a due date.
/// </summary>
/// <param name="recurringJournalId">The recurring journal.</param>
/// <param name="runDate">The due date.</param>
/// <param name="journalEntryId">The journal that was posted.</param>
public sealed class RecurringJournalRun(Guid recurringJournalId, DateOnly runDate, Guid journalEntryId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the recurring journal.
    /// </summary>
    public Guid RecurringJournalId { get; } = recurringJournalId;

    /// <summary>
    /// Gets the due date of the run.
    /// </summary>
    public DateOnly RunDate { get; } = runDate;

    /// <summary>
    /// Gets the journal that was posted.
    /// </summary>
    public Guid JournalEntryId { get; } = journalEntryId;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
