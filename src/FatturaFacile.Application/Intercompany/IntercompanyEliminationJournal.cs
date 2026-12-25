// <copyright file="IntercompanyEliminationJournal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Builds the elimination and consolidation journal of a run line by line: each line shows what its account held before and after it.
/// The balances of the members come first, then the adjustments of the run, then the active manual adjustments.
/// </summary>
public static class IntercompanyEliminationJournal
{
    /// <summary>The type of the manual adjustments.</summary>
    public const string ManualType = "manual";

    /// <summary>Builds the journal.</summary>
    /// <param name="run">The run.</param>
    /// <param name="balances">The balances of the run.</param>
    /// <param name="adjustments">The adjustments of the run.</param>
    /// <param name="lines">The lines of the adjustments.</param>
    /// <param name="manual">The active manual adjustments.</param>
    /// <param name="type">The elimination type to keep, if any.</param>
    /// <param name="entityTenantId">The entity to keep, if any.</param>
    /// <returns>The journal with the totals of the listed entries.</returns>
    public static IntercompanyEliminationLedgerDto Build(
        ConsolidationRun run,
        IEnumerable<ConsolidationRunBalance> balances,
        IEnumerable<ConsolidationAdjustment> adjustments,
        IReadOnlyList<ConsolidationAdjustmentLine> lines,
        IEnumerable<IntercompanyManualAdjustment> manual,
        string? type,
        Guid? entityTenantId)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(balances);
        ArgumentNullException.ThrowIfNull(adjustments);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(manual);
        var running = balances.GroupBy(b => b.AccountCode, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Sum(b => b.Contribution), StringComparer.Ordinal);
        var types = ConsolidationVocabulary.AdjustmentTypes.ToList();
        var entries = new List<(IntercompanyEliminationEntryDto Entry, decimal Amount)>();

        foreach (var adjustment in adjustments.OrderBy(a => types.IndexOf(a.AdjustmentType)).ThenBy(a => a.Description, StringComparer.Ordinal).ThenBy(a => a.Id))
        {
            var rows = lines
                .Where(l => l.AdjustmentId == adjustment.Id)
                .OrderBy(l => l.LineNumber)
                .Select(l => new IntercompanyManualLine(l.EntityTenantId, l.AccountCode, l.AccountName, l.AccountType, l.Debit, l.Credit))
                .ToList();
            var entry = new IntercompanyEliminationEntryDto
            {
                AdjustmentId = adjustment.Id,
                EliminationType = adjustment.AdjustmentType,
                Description = adjustment.Description,
                RelationId = adjustment.RelationId,
                MemberTenantId = adjustment.MemberTenantId,
                Amount = IntercompanyNumbers.Amount(adjustment.Amount),
                Lines = Replay(rows, running),
            };
            entries.Add((entry, adjustment.Amount));
        }

        foreach (var adjustment in manual.OrderBy(m => m.CreatedAt).ThenBy(m => m.Id))
        {
            var entry = new IntercompanyEliminationEntryDto
            {
                AdjustmentId = adjustment.Id,
                EliminationType = ManualType,
                Description = adjustment.Reason,
                Reference = adjustment.Reference,
                Amount = IntercompanyNumbers.Amount(adjustment.Amount),
                Lines = Replay(ReadLines(adjustment.Lines), running),
            };
            entries.Add((entry, adjustment.Amount));
        }

        var kept = entries
            .Where(e => IsOfType(e.Entry, type) && Concerns(e.Entry, entityTenantId))
            .ToList();
        return new IntercompanyEliminationLedgerDto
        {
            RunId = run.Id,
            Currency = run.GroupCurrency,
            Entries = [.. kept.Select(e => e.Entry)],
            TotalsByType = kept
                .GroupBy(e => e.Entry.EliminationType, StringComparer.Ordinal)
                .ToDictionary(g => g.Key, g => IntercompanyNumbers.Amount(g.Sum(e => e.Amount)), StringComparer.Ordinal),
        };
    }

    /// <summary>Reads the lines a manual adjustment keeps.</summary>
    /// <param name="json">The JSON array.</param>
    /// <returns>The lines.</returns>
    public static IReadOnlyList<IntercompanyManualLine> ReadLines(string json) => JsonSerializer.Deserialize<List<IntercompanyManualLine>>(json) ?? [];

    private static bool IsOfType(IntercompanyEliminationEntryDto entry, string? type) =>
        type is null || string.Equals(entry.EliminationType, type, StringComparison.Ordinal);

    private static bool Concerns(IntercompanyEliminationEntryDto entry, Guid? entityTenantId) =>
        entityTenantId is null || entry.MemberTenantId == entityTenantId || entry.Lines.Any(l => l.EntityTenantId == entityTenantId);

    private static List<IntercompanyEliminationLineDto> Replay(IReadOnlyList<IntercompanyManualLine> lines, Dictionary<string, decimal> running)
    {
        var result = new List<IntercompanyEliminationLineDto>(lines.Count);
        foreach (var line in lines)
        {
            var before = running.GetValueOrDefault(line.AccountCode);
            var after = before + line.Debit - line.Credit;
            running[line.AccountCode] = after;
            result.Add(new IntercompanyEliminationLineDto
            {
                LineNumber = result.Count + 1,
                EntityTenantId = line.EntityTenantId,
                AccountCode = line.AccountCode,
                AccountName = line.AccountName,
                AccountType = line.AccountType,
                Debit = IntercompanyNumbers.Amount(line.Debit),
                Credit = IntercompanyNumbers.Amount(line.Credit),
                PreEliminationAmount = IntercompanyNumbers.Amount(before),
                PostEliminationAmount = IntercompanyNumbers.Amount(after),
            });
        }

        return result;
    }
}
