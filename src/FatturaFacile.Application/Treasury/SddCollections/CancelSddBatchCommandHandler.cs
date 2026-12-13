// <copyright file="CancelSddBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.SddCollections;

/// <summary>Handles <see cref="CancelSddBatchCommand"/>.</summary>
/// <param name="store">The batch store.</param>
/// <param name="batches">The batches.</param>
/// <param name="items">The debits.</param>
/// <param name="mandates">The mandates.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelSddBatchCommandHandler(
    SddBatchStore store,
    IRepository<SddCollectionBatch> batches,
    IRepository<SddCollectionItem> items,
    IRepository<SddMandate> mandates,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelSddBatchCommand, SddCollectionBatchDto>
{
    /// <summary>The reason code of a cancelled debit.</summary>
    public const string CancelledReason = "CANC";

    /// <inheritdoc/>
    public Task<SddCollectionBatchDto> Handle(CancelSddBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SddCollectionBatchDto> HandleCoreAsync(CancelSddBatchCommand request, CancellationToken cancellationToken)
    {
        var batch = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var exported = string.Equals(batch.Status, SddBatchStatuses.Exported, StringComparison.Ordinal);
        if (!exported && !string.Equals(batch.Status, SddBatchStatuses.Draft, StringComparison.Ordinal))
        {
            throw SddCollectionErrors.BatchSent();
        }

        var rows = await store.ItemsAsync(batch.Id, cancellationToken).ConfigureAwait(false);
        if (exported)
        {
            foreach (var group in rows.GroupBy(r => r.MandateId))
            {
                await RestoreMandateAsync(group.Key, group.First(), cancellationToken).ConfigureAwait(false);
            }
        }

        foreach (var item in rows)
        {
            item.Status = SddCollectionItemStatuses.Returned;
            item.ReturnReasonCode = CancelledReason;
            items.Update(item);
        }

        batch.Status = SddBatchStatuses.Cancelled;
        batches.Update(batch);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await store.PresentAsync(batch, cancellationToken).ConfigureAwait(false);
    }

    private async Task RestoreMandateAsync(Guid mandateId, SddCollectionItem item, CancellationToken cancellationToken)
    {
        var mandate = await mandates.GetByIdAsync(mandateId, cancellationToken).ConfigureAwait(false);
        if (mandate is null)
        {
            return;
        }

        mandate.CollectionsCount = Math.Max(0, mandate.CollectionsCount - 1);
        if (mandate.CollectionsCount == 0 && string.Equals(item.SequenceType, SddSequenceTypes.First, StringComparison.Ordinal))
        {
            mandate.FirstSubmittedAt = null;
        }

        mandate.LastCollectionDate = item.PriorCollectionDate;
        mandate.PreviousMandateReference ??= item.AnnouncedMandateReference;
        mandate.PreviousDebtorIban ??= item.AnnouncedDebtorIban;
        mandates.Update(mandate);
    }
}
