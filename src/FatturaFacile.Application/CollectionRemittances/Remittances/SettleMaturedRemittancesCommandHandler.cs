// <copyright file="SettleMaturedRemittancesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>Handles <see cref="SettleMaturedRemittancesCommand"/>.</summary>
/// <param name="batches">The remittances.</param>
/// <param name="items">The receivables.</param>
/// <param name="lines">The credit lines.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="drawing">The credit line drawing.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="time">The clock.</param>
public sealed class SettleMaturedRemittancesCommandHandler(
    IRepository<CollectionRemittanceBatch> batches,
    IRepository<CollectionRemittanceItem> items,
    IRepository<BankCreditLine> lines,
    RemittanceLedger ledger,
    CreditLineDrawing drawing,
    RemittancePresenter presenter,
    IUnitOfWork unitOfWork,
    TimeProvider time) : IRequestHandler<SettleMaturedRemittancesCommand, SettlementSummaryDto>
{
    /// <inheritdoc/>
    public Task<SettlementSummaryDto> Handle(SettleMaturedRemittancesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SettlementSummaryDto> HandleCoreAsync(SettleMaturedRemittancesCommand request, CancellationToken cancellationToken)
    {
        var asOf = request.AsOf ?? DateOnly.FromDateTime(time.GetUtcNow().UtcDateTime);
        var found = request.BatchId is { } wanted
            ? [await presenter.GetAsync(wanted, cancellationToken).ConfigureAwait(false)]
            : await batches.ListAsync(b => b.Status != CollectionBatchStatuses.Settled && b.Status != CollectionBatchStatuses.ClosedWithUnpaids, cancellationToken).ConfigureAwait(false);

        var count = 0;
        var collected = 0;
        var amount = 0m;
        foreach (var batch in found.Where(b => b.Status.IsAnyOf(CollectionBatchStatuses.FileGenerated, CollectionBatchStatuses.Submitted, CollectionBatchStatuses.PartiallySettled)).OrderBy(b => b.BatchNumber))
        {
            var id = batch.Id;
            var rows = await items.ListAsync(i => i.BatchId == id, cancellationToken).ConfigureAwait(false);
            var matured = rows
                .Where(i => i.Status.IsAnyOf(CollectionItemStatuses.Pending, CollectionItemStatuses.Presented) && i.DueDate.AddDays(batch.GraceDays) <= asOf)
                .OrderBy(i => i.EndToEndId, StringComparer.Ordinal)
                .ToList();
            if (matured.Count == 0)
            {
                continue;
            }

            var line = batch.BankCreditLineId is { } lineId ? await lines.GetByIdAsync(lineId, cancellationToken).ConfigureAwait(false) : null;
            var interest = line is null ? 0m : matured.Sum(i => RemittanceMath.Interest(i.AdvanceAmount, line.InterestRatePercentage, batch.ExecutionDate, i.DueDate, batch.Currency));
            var date = asOf > batch.ExecutionDate ? asOf : batch.ExecutionDate;
            var entry = await ledger.SettlementAsync(batch, matured, interest, date, cancellationToken).ConfigureAwait(false);
            foreach (var item in matured)
            {
                item.Status = CollectionItemStatuses.Collected;
                item.SettlementJournalEntryId = entry;
                item.SettledAt = time.GetUtcNow().UtcDateTime;
                items.Update(item);
            }

            await drawing.ReleaseAsync(batch.BankCreditLineId, matured.Sum(i => i.AdvanceAmount), cancellationToken).ConfigureAwait(false);
            batch.Status = BatchClosing.StatusOf(batch.Status, rows);
            batches.Update(batch);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            count++;
            collected += matured.Count;
            amount += matured.Sum(i => i.Amount);
        }

        return new SettlementSummaryDto(count, collected, amount);
    }
}
