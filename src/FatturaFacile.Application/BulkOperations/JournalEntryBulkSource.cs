// <copyright file="JournalEntryBulkSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Journal entries, export and audit only.</summary>
/// <param name="repository">The journal entries.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenant">The tenant.</param>
public sealed class JournalEntryBulkSource(IRepository<JournalEntry> repository, IQueryExecutor executor, ITenantProvider tenant)
    : BulkReadSource<JournalEntry>(repository, executor, tenant)
{
    /// <inheritdoc/>
    public override IReadOnlyList<string> Entities { get; } = ["journal_entries"];

    /// <inheritdoc/>
    protected override IReadOnlyDictionary<string, string?> Read(JournalEntry record)
    {
        ArgumentNullException.ThrowIfNull(record);
        return new Dictionary<string, string?>(StringComparer.Ordinal)
        {
            ["entry_number"] = record.EntryNumber,
            ["posting_date"] = BulkTextFormat.Date(record.PostingDate),
            ["document_date"] = BulkTextFormat.Date(record.DocumentDate),
            ["journal_type"] = record.JournalType,
            ["description"] = record.Description,
            ["status"] = record.Status,
            ["total_amount"] = BulkTextFormat.Number(record.TotalAmount),
        };
    }
}
