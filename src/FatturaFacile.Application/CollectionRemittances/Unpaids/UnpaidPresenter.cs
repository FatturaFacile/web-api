// <copyright file="UnpaidPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>Shapes the unpaid returns with their remittance, customer, reopened receivable, debit note and rating.</summary>
/// <param name="batches">The remittances.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="reopened">The reopened receivables.</param>
/// <param name="notes">The debit notes.</param>
/// <param name="ratings">The ratings.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UnpaidPresenter(
    IRepository<CollectionRemittanceBatch> batches,
    IRepository<Contact> contacts,
    IRepository<ReopenedInstallment> reopened,
    IRepository<PenaltyDebitNote> notes,
    IRepository<CustomerCollectionRating> ratings,
    IMapper mapper)
{
    /// <summary>Shapes the returns.</summary>
    /// <param name="rows">The returns.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answers.</returns>
    public Task<IReadOnlyList<UnpaidReturnDto>> PresentAsync(IReadOnlyList<UnpaidReturn> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentAsyncCoreAsync(rows, cancellationToken);
    }

    private async Task<IReadOnlyList<UnpaidReturnDto>> PresentAsyncCoreAsync(IReadOnlyList<UnpaidReturn> rows, CancellationToken cancellationToken)
    {
        if (rows.Count == 0)
        {
            return [];
        }

        var batchIds = rows.Select(r => r.BatchId).Distinct().ToList();
        var customerIds = rows.Select(r => r.CustomerId).Distinct().ToList();
        var reopenedIds = rows.Select(r => r.ReopenedInstallmentId ?? Guid.Empty).ToList();
        var noteIds = rows.Select(r => r.PenaltyDebitNoteId ?? Guid.Empty).ToList();
        var numbers = (await batches.ListAsync(b => batchIds.Contains(b.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(b => b.Id, b => b.BatchNumber);
        var names = (await contacts.ListAsync(c => customerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.DisplayName);
        var open = (await reopened.ListAsync(r => reopenedIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
        var debit = (await notes.ListAsync(n => noteIds.Contains(n.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(n => n.Id);
        var scores = (await ratings.ListAsync(r => customerIds.Contains(r.CustomerId), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.CustomerId);
        return
        [
            .. rows.Select(row =>
            {
                var dto = mapper.Map<UnpaidReturnDto>(row);
                dto.BatchNumber = numbers.TryGetValue(row.BatchId, out var number) ? number : null;
                dto.CustomerName = names.GetValueOrDefault(row.CustomerId);
                if (row.ReopenedInstallmentId is { } receivable && open.TryGetValue(receivable, out var back))
                {
                    dto.ReopenedDueDate = back.DueDate;
                    dto.ReopenedStatus = back.Status;
                }

                if (row.PenaltyDebitNoteId is { } noteId && debit.TryGetValue(noteId, out var note))
                {
                    dto.PenaltyDebitNoteNumber = note.NoteNumber;
                    dto.PenaltyDebitNoteStatus = note.Status;
                }

                dto.Rating = scores.TryGetValue(row.CustomerId, out var rating) ? new CustomerRatingDto(rating.Score, rating.UnpaidCount, rating.RiskStatus) : null;
                return dto;
            }),
        ];
    }
}
