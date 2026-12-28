// <copyright file="IntercompanyReconciliationPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Turns batches and items into their DTOs.
/// </summary>
/// <param name="items">The items.</param>
/// <param name="scope">The names of the entities.</param>
/// <param name="mapper">The mapper.</param>
public sealed class IntercompanyReconciliationPresenter(IRepository<IntercompanyReconciliationItem> items, IntercompanyGroupScope scope, IMapper mapper)
{
    /// <summary>Computes the totals of the items of a batch.</summary>
    /// <param name="rows">The items.</param>
    /// <returns>The totals.</returns>
    public static IntercompanyBatchTotalsDto TotalsOf(IReadOnlyCollection<IntercompanyReconciliationItem> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        int Count(string status) => rows.Count(r => string.Equals(r.Status, status, StringComparison.Ordinal));
        return new IntercompanyBatchTotalsDto
        {
            Items = rows.Count,
            Matched = Count(IntercompanyVocabulary.Matched),
            Unmatched = Count(IntercompanyVocabulary.Unmatched),
            Disputed = Count(IntercompanyVocabulary.Disputed),
            WrittenOff = Count(IntercompanyVocabulary.WrittenOff),
            Adjusted = Count(IntercompanyVocabulary.Adjusted),
            DifferenceByAnomaly = IntercompanyVocabulary.AnomalyTypes
                .Where(type => !string.Equals(type, IntercompanyVocabulary.NoAnomaly, StringComparison.Ordinal))
                .ToDictionary(
                    type => type,
                    type => IntercompanyNumbers.Amount(rows
                        .Where(r => Counts(r, type))
                        .Sum(r => Math.Abs(r.DifferenceGroupCurrency))),
                    StringComparer.Ordinal),
        };
    }

    /// <summary>Presents batches with their totals.</summary>
    /// <param name="batches">The batches.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs.</returns>
    public Task<IReadOnlyList<IntercompanyReconciliationBatchDto>> BatchesAsync(IReadOnlyList<IntercompanyReconciliationBatch> batches, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batches);
        return BatchesCoreAsync(batches, cancellationToken);
    }

    /// <summary>Presents one batch.</summary>
    /// <param name="batch">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public async Task<IntercompanyReconciliationBatchDto> BatchAsync(IntercompanyReconciliationBatch batch, CancellationToken cancellationToken) =>
        (await BatchesAsync([batch], cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Presents items with the names of the entities.</summary>
    /// <param name="rows">The items.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTOs.</returns>
    public Task<IReadOnlyList<IntercompanyReconciliationItemDto>> ItemsAsync(IReadOnlyList<IntercompanyReconciliationItem> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return ItemsCoreAsync(rows, cancellationToken);
    }

    /// <summary>Presents one item.</summary>
    /// <param name="item">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public async Task<IntercompanyReconciliationItemDto> ItemAsync(IntercompanyReconciliationItem item, CancellationToken cancellationToken) =>
        (await ItemsAsync([item], cancellationToken).ConfigureAwait(false))[0];

    private static bool Counts(IntercompanyReconciliationItem item, string anomaly) =>
        string.Equals(item.AnomalyType, anomaly, StringComparison.Ordinal)
        && !string.Equals(item.Status, IntercompanyVocabulary.WrittenOff, StringComparison.Ordinal)
        && !string.Equals(item.Status, IntercompanyVocabulary.Adjusted, StringComparison.Ordinal);

    private async Task<IReadOnlyList<IntercompanyReconciliationBatchDto>> BatchesCoreAsync(IReadOnlyList<IntercompanyReconciliationBatch> batches, CancellationToken cancellationToken)
    {
        var ids = batches.Select(b => b.Id).ToArray();
        var rows = ids.Length == 0
            ? []
            : await items.ListAsync(i => ids.Contains(i.BatchId), cancellationToken).ConfigureAwait(false);
        var byBatch = rows.ToLookup(i => i.BatchId);
        return [.. batches.Select(b => mapper.Map<IntercompanyReconciliationBatchDto>(b) with { Totals = TotalsOf([.. byBatch[b.Id]]) })];
    }

    private async Task<IReadOnlyList<IntercompanyReconciliationItemDto>> ItemsCoreAsync(IReadOnlyList<IntercompanyReconciliationItem> rows, CancellationToken cancellationToken)
    {
        var names = await scope.NamesAsync([.. rows.SelectMany(r => new[] { r.EntityATenantId, r.EntityBTenantId }).Distinct()], cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Select(r => mapper.Map<IntercompanyReconciliationItemDto>(r) with
            {
                EntityAName = names.GetValueOrDefault(r.EntityATenantId) ?? string.Empty,
                EntityBName = names.GetValueOrDefault(r.EntityBTenantId) ?? string.Empty,
            }),
        ];
    }
}
