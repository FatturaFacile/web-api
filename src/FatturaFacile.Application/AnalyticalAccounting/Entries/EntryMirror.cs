// <copyright file="EntryMirror.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>Builds the compensating entry of a reversal (Laravel "AnalyticalPostingService::mirror"): the same dimensions with the amounts negated.</summary>
public static class EntryMirror
{
    /// <summary>Mirrors an entry and its lines, and flags the original as reversed by the mirror.</summary>
    /// <param name="entry">The entry to reverse; it is flagged as reversed.</param>
    /// <param name="lines">The lines of the entry.</param>
    /// <param name="reason">The reason, used as the description; "Reversal of {id}" when it is not given.</param>
    /// <returns>The reversal entry and its lines.</returns>
    public static (AnalyticalEntry Reversal, IReadOnlyList<AnalyticalEntryLine> Lines) Reverse(AnalyticalEntry entry, IEnumerable<AnalyticalEntryLine> lines, string? reason)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(lines);
        var reversal = new AnalyticalEntry
        {
            EntryType = AnalyticalEntryTypes.Reversal,
            PostingDate = entry.PostingDate,
            PeriodKey = entry.PeriodKey,
            Currency = entry.Currency,
            Description = reason ?? ("Reversal of " + entry.Id),
            SourceType = entry.SourceType,
            SourceId = entry.SourceId,
            GlJournalEntryId = entry.GlJournalEntryId,
            InvoiceId = entry.InvoiceId,
            ApportionmentRunId = entry.ApportionmentRunId,
        };
        var mirrored = lines.OrderBy(l => l.LineNumber).Select(line => new AnalyticalEntryLine
        {
            AnalyticalEntryId = reversal.Id,
            LineNumber = line.LineNumber,
            CostCenterId = line.CostCenterId,
            ProfitCenterId = line.ProfitCenterId,
            ProjectId = line.ProjectId,
            ProductLineId = line.ProductLineId,
            CostElementType = line.CostElementType,
            Amount = -line.Amount,
            PostingDate = line.PostingDate,
            PeriodKey = line.PeriodKey,
            DerivationSource = line.DerivationSource,
            ApportionmentStepId = line.ApportionmentStepId,
            Description = line.Description,
        }).ToList();
        entry.IsReversed = true;
        entry.ReversedByEntryId = reversal.Id;
        return (reversal, mirrored);
    }
}
