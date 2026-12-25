// <copyright file="GroupDataEraser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Removes what belongs to a perimeter or to one of its entities; the caller saves.</summary>
/// <param name="packages">The reporting packages.</param>
/// <param name="mappings">The account mappings.</param>
/// <param name="runs">The translations.</param>
/// <param name="journals">The journals.</param>
/// <param name="journalLines">The journal lines.</param>
/// <param name="schedules">The goodwill schedules.</param>
/// <param name="lots">The lots.</param>
public sealed class GroupDataEraser(
    GroupPackageStore packages,
    IRepository<PerimeterAccountMapping> mappings,
    IRepository<CurrencyTranslationRun> runs,
    IRepository<EliminationJournal> journals,
    IRepository<EliminationJournalLine> journalLines,
    IRepository<GoodwillSchedule> schedules,
    IRepository<InventoryProfitLot> lots)
{
    /// <summary>Removes everything a perimeter holds.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task ErasePerimeterAsync(Guid perimeterId, CancellationToken cancellationToken)
    {
        await packages.RemovePerimeterAsync(perimeterId, cancellationToken).ConfigureAwait(false);
        Remove(mappings, await mappings.ListAsync(x => x.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false));
        Remove(runs, await runs.ListAsync(x => x.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false));
        Remove(journalLines, await journalLines.ListAsync(x => x.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false));
        Remove(journals, await journals.ListAsync(x => x.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false));
        Remove(schedules, await schedules.ListAsync(x => x.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false));
        Remove(lots, await lots.ListAsync(x => x.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Removes what an entity holds: its package, mappings, translation, schedules, lots and the journals that touch it or a run.</summary>
    /// <param name="perimeterId">The perimeter.</param>
    /// <param name="nodeId">The entity.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task EraseNodeAsync(Guid perimeterId, Guid nodeId, CancellationToken cancellationToken)
    {
        await packages.RemoveAsync(nodeId, cancellationToken).ConfigureAwait(false);
        Remove(mappings, await mappings.ListAsync(x => x.PerimeterId == perimeterId && (x.NodeId == nodeId || x.CounterpartyNodeId == nodeId), cancellationToken).ConfigureAwait(false));
        Remove(runs, await runs.ListAsync(x => x.NodeId == nodeId, cancellationToken).ConfigureAwait(false));
        Remove(schedules, await schedules.ListAsync(x => x.NodeId == nodeId, cancellationToken).ConfigureAwait(false));
        Remove(lots, await lots.ListAsync(x => x.PerimeterId == perimeterId && (x.SellerNodeId == nodeId || x.BuyerNodeId == nodeId), cancellationToken).ConfigureAwait(false));

        var touching = (await journalLines.ListAsync(x => x.PerimeterId == perimeterId && (x.NodeId == nodeId || x.CounterpartyNodeId == nodeId), cancellationToken).ConfigureAwait(false))
            .Select(l => l.JournalId)
            .ToHashSet();
        var doomed = (await journals.ListAsync(x => x.PerimeterId == perimeterId, cancellationToken).ConfigureAwait(false))
            .Where(j => j.IsAutomatic || touching.Contains(j.Id))
            .ToList();
        Guid[] journalIds = [.. doomed.Select(j => j.Id)];
        Remove(journalLines, await journalLines.ListAsync(x => journalIds.Contains(x.JournalId), cancellationToken).ConfigureAwait(false));
        Remove(journals, doomed);
    }

    private static void Remove<T>(IRepository<T> repository, IReadOnlyList<T> rows)
        where T : class, IEntity
    {
        foreach (var row in rows)
        {
            repository.Remove(row);
        }
    }
}
