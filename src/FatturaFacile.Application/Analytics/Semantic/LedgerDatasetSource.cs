// <copyright file="LedgerDatasetSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>Posted lines of the statutory ledger, opening and closing entries excluded, in the functional currency.</summary>
/// <param name="entries">The journal entries.</param>
/// <param name="lines">The journal lines.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="loader">The shared reader.</param>
public sealed class LedgerDatasetSource(
    IRepository<JournalEntry> entries,
    IRepository<JournalLine> lines,
    IRepository<LedgerAccount> accounts,
    SemanticLoader loader) : ISemanticSource
{
    /// <inheritdoc/>
    public SemanticDataset Dataset { get; } = new(
        "ledger",
        "General ledger",
        "Posted lines of the statutory ledger, opening and closing entries excluded, in the functional currency.",
        "ledger",
        "posting_date",
        [
            new("posting_date", "Posting date", SemanticFieldTypes.Date),
            new("account_code", "Account code"),
            new("account_name", "Account"),
            new("account_type", "Account type"),
            new("journal_type", "Journal type"),
            new("entry_number", "Entry number"),
        ],
        [
            new("debit", "Debit", MeasureUnits.Currency),
            new("credit", "Credit", MeasureUnits.Currency),
            new("balance", "Debit minus credit", MeasureUnits.Currency),
            new("line_count", "Lines", MeasureUnits.Count, MeasureAggregation.Count),
        ]);

    /// <inheritdoc/>
    public async Task<IReadOnlyList<IReadOnlyDictionary<string, object?>>> LoadAsync(PeriodWindow? window, CancellationToken cancellationToken)
    {
        var (from, to) = SemanticRows.Bounds(window);
#pragma warning disable S1067 // One database predicate: splitting it would change the query.
        var found = await SemanticLoader
            .ReadAsync(
                entries,
                e => (e.Status == "posted" || e.Status == "reversed")
                    && e.LedgerType == "statutory"
                    && e.JournalType != "opening"
                    && e.JournalType != "closing"
                    && (e.SourceDocumentType == null || (e.SourceDocumentType != "opening_balance" && e.SourceDocumentType != "year_end_closing"))
                    && e.PostingDate >= from
                    && e.PostingDate <= to,
                cancellationToken)
            .ConfigureAwait(false);
#pragma warning restore S1067
        var posted = found.Where(e => loader.InScope(e.CompanyId)).ToDictionary(e => e.Id);
        var ids = posted.Keys.ToList();
        var details = await SemanticLoader.ReadAsync(lines, l => ids.Contains(l.JournalEntryId), cancellationToken).ConfigureAwait(false);
        var accountIds = details.Select(l => l.AccountId).Distinct().ToList();
        var chart = (await accounts.ListAsync(a => accountIds.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);
        var rows = new List<IReadOnlyDictionary<string, object?>>(details.Count);
        foreach (var line in details)
        {
            if (!chart.TryGetValue(line.AccountId, out var account))
            {
                continue;
            }

            var entry = posted[line.JournalEntryId];
            var debit = line.FunctionalDebit ?? line.DebitAmount;
            var credit = line.FunctionalCredit ?? line.CreditAmount;
            rows.Add(SemanticRows.Row(
                ("posting_date", entry.PostingDate),
                ("account_code", account.AccountCode),
                ("account_name", account.Name),
                ("account_type", account.AccountType),
                ("journal_type", entry.JournalType),
                ("entry_number", entry.EntryNumber),
                ("debit", debit),
                ("credit", credit),
                ("balance", debit - credit),
                ("line_count", null)));
        }

        return rows;
    }
}
