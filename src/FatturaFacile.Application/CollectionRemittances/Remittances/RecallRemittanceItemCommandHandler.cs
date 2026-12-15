// <copyright file="RecallRemittanceItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Handles <see cref="RecallRemittanceItemCommand"/>.</summary>
/// <param name="items">The receivables.</param>
/// <param name="batches">The remittances.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="drawing">The credit lines.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
public sealed class RecallRemittanceItemCommandHandler(
    IRepository<CollectionRemittanceItem> items,
    IRepository<CollectionRemittanceBatch> batches,
    RemittancePresenter presenter,
    RemittanceLedger ledger,
    CreditLineDrawing drawing,
    IUnitOfWork unitOfWork,
    TimeProvider time) : IRequestHandler<RecallRemittanceItemCommand, RemittanceItemDto>
{
    /// <inheritdoc/>
    public Task<RemittanceItemDto> Handle(RecallRemittanceItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RemittanceItemDto> HandleCoreAsync(RecallRemittanceItemCommand request, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(request.ItemId, cancellationToken).ConfigureAwait(false) ?? throw CollectionErrors.ItemNotFound();
        if (item.Status is not (CollectionItemStatuses.Pending or CollectionItemStatuses.Presented))
        {
            throw CollectionErrors.ItemNotRecallable(item.Status);
        }

        var batch = await presenter.GetAsync(item.BatchId, cancellationToken).ConfigureAwait(false);
        _ = await ledger.ReturnAsync(batch, item, 0m, DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime), cancellationToken).ConfigureAwait(false);
        item.Status = CollectionItemStatuses.Recalled;
        items.Update(item);
        await drawing.ReleaseAsync(batch.BankCreditLineId, item.AdvanceAmount, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var id = batch.Id;
        batch.Status = BatchClosing.StatusOf(batch.Status, await items.ListAsync(i => i.BatchId == id, cancellationToken).ConfigureAwait(false));
        batches.Update(batch);
        return (await presenter.ItemsAsync([item], cancellationToken).ConfigureAwait(false))[0];
    }
}
