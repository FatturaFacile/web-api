// <copyright file="GroupWorksheetService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Reads the results of the last run of a perimeter.</summary>
/// <param name="views">The perimeters.</param>
/// <param name="nodes">The entities.</param>
/// <param name="runs">The translations.</param>
/// <param name="journals">The journals.</param>
/// <param name="lines">The journal lines.</param>
public sealed class GroupWorksheetService(
    PerimeterViews views,
    IRepository<OwnershipNode> nodes,
    IRepository<CurrencyTranslationRun> runs,
    IRepository<EliminationJournal> journals,
    IRepository<EliminationJournalLine> lines)
{
    /// <summary>Loads the worksheet of a perimeter.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>The worksheet.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The inputs changed since the last run, or there was none.</exception>
    public async Task<GroupWorksheet> LoadAsync(Guid perimeterId, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireAsync(perimeterId, cancellationToken).ConfigureAwait(false);
        if (string.Equals(perimeter.Status, GroupConsolidationVocabulary.StatusDraft, StringComparison.Ordinal))
        {
            throw GroupConsolidationErrors.ConsolidationNotExecuted();
        }

        var members = GroupNodeInfoFactory.Create(await nodes.ListAsync(n => n.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false));
        var stored = (await runs.ListAsync(r => r.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.NodeId);
        List<EliminationJournal> books =
        [
            .. (await journals.ListAsync(j => j.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false))
                .OrderByDescending(j => j.IsAutomatic)
                .ThenBy(j => j.Number, StringComparer.Ordinal),
        ];
        var bookLines = (await lines.ListAsync(l => l.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.LineNo)
            .ToLookup(l => l.JournalId);
        return Pivot(perimeter, members, stored, books, bookLines);
    }

    private static GroupWorksheet Pivot(
        GroupPerimeter perimeter,
        IReadOnlyList<GroupNodeInfo> members,
        Dictionary<Guid, CurrencyTranslationRun> stored,
        List<EliminationJournal> books,
        ILookup<Guid, EliminationJournalLine> bookLines)
    {
        var cells = new Dictionary<string, IReadOnlyDictionary<string, decimal>>(StringComparer.Ordinal);
        var translated = new Dictionary<Guid, IReadOnlyList<GroupStoredLine>>();
        var aggregate = new Dictionary<string, decimal>(StringComparer.Ordinal);
        var opening = new Dictionary<string, decimal>(StringComparer.Ordinal);
        var natures = new Dictionary<string, string>(StringComparer.Ordinal);
        var codes = new SortedSet<string>(StringComparer.Ordinal);
        List<string> columns = [];
        foreach (var node in members)
        {
            var key = GroupWorksheetBalances.EntityPrefix + node.Id.ToString();
            columns.Add(key);
            var run = stored.GetValueOrDefault(node.Id);
            var rows = run is null ? [] : GroupRunStore.ReadStoredLines(run.LinesJson);
            translated[node.Id] = rows;
            var balances = GroupWorksheetBalances.Entity(rows, run?.Cta ?? 0m);
            cells[key] = balances;
            foreach (var (account, amount) in balances)
            {
                _ = codes.Add(account);
                GroupWorksheetBalances.Add(aggregate, account, GroupMath.Round(amount * node.Share));
            }

            foreach (var row in rows)
            {
                _ = natures.TryAdd(GroupWorksheetBalances.Account(row), row.Nature);
            }

            if (run is not null)
            {
                GroupWorksheetBalances.AddOpening(opening, GroupRunStore.ReadStoredLines(run.OpeningLinesJson), node.Share);
            }
        }

        var phases = GroupWorksheetBalances.Phases.ToDictionary(p => p, _ => new Dictionary<string, decimal>(StringComparer.Ordinal), StringComparer.Ordinal);
        foreach (var journal in books)
        {
            var column = phases[GroupWorksheetBalances.Column(journal.Phase)];
            foreach (var line in bookLines[journal.Id])
            {
                GroupWorksheetBalances.Add(column, line.AccountCode, line.Debit - line.Credit);
            }
        }

        var final = new Dictionary<string, decimal>(aggregate, StringComparer.Ordinal);
        cells[GroupWorksheetBalances.Aggregate] = aggregate;
        foreach (var phase in GroupWorksheetBalances.Phases)
        {
            cells[phase] = phases[phase];
            foreach (var (account, amount) in phases[phase])
            {
                GroupWorksheetBalances.Add(final, account, amount);
            }
        }

        cells[GroupWorksheetBalances.Final] = final;
        codes.UnionWith(final.Keys);
        columns.AddRange([GroupWorksheetBalances.Aggregate, .. GroupWorksheetBalances.Phases, GroupWorksheetBalances.Final]);
        return new GroupWorksheet
        {
            Perimeter = perimeter,
            Nodes = members,
            Runs = stored,
            Lines = translated,
            Journals = books,
            JournalLines = bookLines,
            Cells = cells,
            Columns = columns,
            Codes = [.. codes],
            Opening = opening,
            Natures = natures,
        };
    }
}
