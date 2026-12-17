// <copyright file="MesSyncFeed.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ManufacturingMes.Sync;

/// <summary>
/// The change feed of a resource. It is brought up to date when pulled: every entity whose payload differs from the last
/// published one gets the next sequence, and entities no longer published become tombstones.
/// </summary>
/// <param name="collector">The current entities.</param>
/// <param name="entries">The published entities.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class MesSyncFeed(
    MesReferenceCollector collector,
    IRepository<ManufacturingMesSyncEntry> entries,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Publishes the changes of a resource.</summary>
    /// <param name="resource">The resource.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries of the resource and the highest sequence of the company.</returns>
    public async Task<(IReadOnlyList<ManufacturingMesSyncEntry> Entries, long Watermark)> RefreshAsync(string resource, CancellationToken cancellationToken)
    {
        var all = await entries.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        var known = all.Where(e => string.Equals(e.Resource, resource, StringComparison.Ordinal)).ToDictionary(e => e.EntityId);
        var watermark = all.Count == 0 ? 0L : all.Max(e => e.Seq);
        var sources = await collector.CollectAsync(resource, cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        var changed = false;
        foreach (var source in sources)
        {
            var isNew = !known.TryGetValue(source.EntityId, out var entry);
            if (!isNew && !entry!.Removed && string.Equals(entry.Payload, source.Payload, StringComparison.Ordinal))
            {
                continue;
            }

            entry ??= new ManufacturingMesSyncEntry { Resource = resource, EntityId = source.EntityId };
            Stamp(entry, ++watermark, source.Payload, removed: false, now);
            entry.EffectiveFrom = source.EffectiveFrom;
            changed = true;
            if (isNew)
            {
                await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
                known.Add(source.EntityId, entry);
            }
        }

        var published = sources.Select(s => s.EntityId).ToHashSet();
        var today = collector.Today();
        foreach (var entry in known.Values.Where(e => !e.Removed && !published.Contains(e.EntityId) && (e.EffectiveFrom is null || e.EffectiveFrom >= today)))
        {
            Stamp(entry, ++watermark, "{}", removed: true, now);
            changed = true;
        }

        if (changed)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return ([.. known.Values], watermark);
    }

    private static void Stamp(ManufacturingMesSyncEntry entry, long seq, string payload, bool removed, DateTime now)
    {
        entry.Seq = seq;
        entry.Payload = payload;
        entry.Removed = removed;
        entry.ChangedAt = now;
    }
}
