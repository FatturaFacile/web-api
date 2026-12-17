// <copyright file="RevisionReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Plm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Builds the responses of revisions with their items.</summary>
/// <param name="items">The items.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RevisionReader(IRepository<ManufacturingItem> items, IMapper mapper)
{
    /// <summary>Describes revisions.</summary>
    /// <param name="revisions">The revisions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The responses in the same order.</returns>
    public Task<IReadOnlyList<RevisionDto>> DescribeAsync(IReadOnlyCollection<ItemRevision> revisions, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(revisions);
        return DescribeCoreAsync(revisions, cancellationToken);
    }

    /// <summary>Describes one revision.</summary>
    /// <param name="revision">The revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    public async Task<RevisionDto> DescribeAsync(ItemRevision revision, CancellationToken cancellationToken) =>
        (await DescribeAsync([revision], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<RevisionDto>> DescribeCoreAsync(IReadOnlyCollection<ItemRevision> revisions, CancellationToken cancellationToken)
    {
        var ids = revisions.Select(r => r.ItemId).Distinct().ToList();
        var found = (await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        return
        [
            .. revisions.Select(r => mapper.Map<RevisionDto>(r) with
            {
                Item = found.TryGetValue(r.ItemId, out var item)
                    ? new RevisionItemDto { Id = item.Id, ItemCode = item.ItemCode, Name = item.Name }
                    : null,
            }),
        ];
    }
}
