// <copyright file="SubmitSddBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Handles <see cref="SubmitSddBatchCommand"/>.</summary>
/// <param name="store">The batch store.</param>
/// <param name="batches">The batches.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitSddBatchCommandHandler(SddBatchStore store, IRepository<SddCollectionBatch> batches, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<SubmitSddBatchCommand, SddCollectionBatchDto>
{
    /// <inheritdoc/>
    public Task<SddCollectionBatchDto> Handle(SubmitSddBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddCollectionBatchDto> HandleCoreAsync(SubmitSddBatchCommand request, CancellationToken cancellationToken)
    {
        var batch = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(batch.Status, SddBatchStatuses.Exported, StringComparison.Ordinal))
        {
            throw SddCollectionErrors.NotExported();
        }

        batch.Status = SddBatchStatuses.Submitted;
        batch.SubmittedAt = clock.UtcNow;
        batches.Update(batch);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(batch, cancellationToken).ConfigureAwait(false);
    }
}
