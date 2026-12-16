// <copyright file="BatchReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Batches;

/// <summary>Loads batches for the API.</summary>
/// <param name="batches">The batches.</param>
/// <param name="notices">The notices.</param>
/// <param name="noticeReader">The notice reader.</param>
/// <param name="mapper">The mapper.</param>
public sealed class BatchReader(IRepository<DunningBatch> batches, IRepository<DunningNotice> notices, NoticeReader noticeReader, IMapper mapper)
{
    /// <summary>Loads a batch.</summary>
    /// <param name="id">The batch to load.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch entity.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The batch does not exist.</exception>
    public async Task<DunningBatch> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await batches.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DebtNoticeErrors.BatchNotFound();

    /// <summary>Presents a batch with its notices.</summary>
    /// <param name="batch">The batch to present.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch for the API.</returns>
    public Task<BatchDto> PresentAsync(DunningBatch batch, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(batch);
        return PresentCoreAsync(batch, cancellationToken);
    }

    private async Task<BatchDto> PresentCoreAsync(DunningBatch batch, CancellationToken cancellationToken)
    {
        var own = (await notices.ListAsync(n => n.BatchId == batch.Id, cancellationToken).ConfigureAwait(false)).OrderBy(n => n.Number, StringComparer.Ordinal).ToList();
        var presented = await noticeReader.PresentAsync(own, cancellationToken).ConfigureAwait(false);
        return mapper.Map<BatchDto>(batch) with { Notices = presented };
    }
}
