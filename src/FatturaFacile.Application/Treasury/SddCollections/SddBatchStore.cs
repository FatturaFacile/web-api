// <copyright file="SddBatchStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Reads and presents the collection batches.</summary>
/// <param name="batches">The batches.</param>
/// <param name="items">The debits.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SddBatchStore(IRepository<SddCollectionBatch> batches, IRepository<SddCollectionItem> items, IMapper mapper)
{
    /// <summary>Reads one batch of the tenant.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch found.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The batch does not exist.</exception>
    public async Task<SddCollectionBatch> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await batches.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SddCollectionErrors.BatchNotFound();

    /// <summary>Reads the debits of a batch, in the order they were prepared.</summary>
    /// <param name="batchId">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The debits.</returns>
    public async Task<IReadOnlyList<SddCollectionItem>> ItemsAsync(Guid batchId, CancellationToken cancellationToken) =>
        [.. (await items.ListAsync(i => i.BatchId == batchId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.CreatedAt).ThenBy(i => i.Id)];

    /// <summary>Presents a batch with its debits.</summary>
    /// <param name="batch">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public Task<SddCollectionBatchDto> PresentAsync(SddCollectionBatch batch, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        return PresentCoreAsync(batch, cancellationToken);
    }

    private async Task<SddCollectionBatchDto> PresentCoreAsync(SddCollectionBatch batch, CancellationToken cancellationToken)
    {
        var rows = await ItemsAsync(batch.Id, cancellationToken).ConfigureAwait(false);
        return mapper.Map<SddCollectionBatchDto>(batch) with { Items = mapper.Map<IReadOnlyList<SddCollectionItemDto>>(rows) };
    }
}
