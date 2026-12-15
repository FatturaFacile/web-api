// <copyright file="SubmitRemittanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Handles <see cref="SubmitRemittanceCommand"/>.</summary>
/// <param name="presenter">The presenter.</param>
/// <param name="batches">The remittances.</param>
/// <param name="items">The receivables.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitRemittanceCommandHandler(
    RemittancePresenter presenter,
    IRepository<CollectionRemittanceBatch> batches,
    IRepository<CollectionRemittanceItem> items,
    IUnitOfWork unitOfWork) : IRequestHandler<SubmitRemittanceCommand, RemittanceBatchDto>
{
    /// <inheritdoc/>
    public Task<RemittanceBatchDto> Handle(SubmitRemittanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RemittanceBatchDto> HandleCoreAsync(SubmitRemittanceCommand request, CancellationToken cancellationToken)
    {
        var batch = await presenter.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(batch.Status, CollectionBatchStatuses.FileGenerated, StringComparison.Ordinal))
        {
            throw CollectionErrors.BatchNotSubmittable(batch.Status);
        }

        var id = batch.Id;
        foreach (var item in await items.ListAsync(i => i.BatchId == id && i.Status == CollectionItemStatuses.Pending, cancellationToken).ConfigureAwait(false))
        {
            item.Status = CollectionItemStatuses.Presented;
            items.Update(item);
        }

        batch.Status = CollectionBatchStatuses.Submitted;
        batches.Update(batch);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.DetailAsync(batch, cancellationToken).ConfigureAwait(false);
    }
}
