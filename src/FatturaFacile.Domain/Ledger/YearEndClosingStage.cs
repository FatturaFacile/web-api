// <copyright file="YearEndClosingStage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A completed stage of the year-end closing workflow of one fiscal year and ledger book (table "year_end_closing_stages", Laravel
/// "Modules\GeneralLedger\Models\YearEndClosingStage"). Each stage is recorded once; the summary is a JSON object.
/// </summary>
public sealed class YearEndClosingStage : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="YearEndClosingStage"/> class.
    /// </summary>
    /// <param name="fiscalYearId">The fiscal year.</param>
    /// <param name="ledgerType">The ledger type of the book ("statutory", "tax" or "ifrs").</param>
    /// <param name="stage">The stage number, from 1 to 4.</param>
    /// <param name="journalEntryId">The journal the stage posted, if any.</param>
    /// <param name="summaryJson">The summary figures as a JSON object.</param>
    /// <param name="executedBy">The user who ran the stage.</param>
    /// <param name="executedAt">The instant the stage ran.</param>
    public YearEndClosingStage(Guid fiscalYearId, string ledgerType, int stage, Guid? journalEntryId, string? summaryJson, Guid executedBy, DateTime executedAt)
    {
        if (stage < 1 || stage > FiscalCalendarRules.YearEndStages.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(stage), stage, "The stage must be between 1 and 4.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(ledgerType);
        FiscalYearId = fiscalYearId;
        LedgerType = ledgerType;
        Stage = stage;
        StageKey = FiscalCalendarRules.YearEndStages[stage - 1];
        JournalEntryId = journalEntryId;
        SummaryJson = summaryJson;
        ExecutedBy = executedBy;
        ExecutedAt = executedAt;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the fiscal year.
    /// </summary>
    public Guid FiscalYearId { get; }

    /// <summary>
    /// Gets the ledger type of the book.
    /// </summary>
    public string LedgerType { get; }

    /// <summary>
    /// Gets the stage number.
    /// </summary>
    public int Stage { get; }

    /// <summary>
    /// Gets the key of the stage ("period_lock", "net_result", "closing" or "opening").
    /// </summary>
    public string StageKey { get; }

    /// <summary>
    /// Gets the journal the stage posted, if any.
    /// </summary>
    public Guid? JournalEntryId { get; }

    /// <summary>
    /// Gets the summary figures as a JSON object.
    /// </summary>
    public string? SummaryJson { get; }

    /// <summary>
    /// Gets the user who ran the stage.
    /// </summary>
    public Guid ExecutedBy { get; }

    /// <summary>
    /// Gets the instant the stage ran.
    /// </summary>
    public DateTime ExecutedAt { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
