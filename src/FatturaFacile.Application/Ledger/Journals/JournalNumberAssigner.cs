// <copyright file="JournalNumberAssigner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Gives a journal its progressive libro giornale number of the fiscal year when it is posted (Laravel "JournalNumberSequence"). The
/// sequences touched during the request are kept, so the journals of one unit of work (the parallel books) are numbered one after
/// the other even before the sequence is saved.
/// </summary>
/// <param name="sequences">The sequence repository.</param>
public sealed class JournalNumberAssigner(IRepository<JournalNumberSequence> sequences)
{
    private readonly Dictionary<Guid, JournalNumberSequence> _touched = [];

    /// <summary>
    /// Numbers a journal in the fiscal year of its period; a journal that has a number keeps it.
    /// </summary>
    /// <param name="entry">The journal.</param>
    /// <param name="period">The fiscal period of the journal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the journal is numbered.</returns>
    public Task AssignAsync(JournalEntry entry, FiscalPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(period);
        return entry.JournalNumber is null ? AssignCoreAsync(entry, period.FiscalYearId, cancellationToken) : Task.CompletedTask;
    }

    private async Task AssignCoreAsync(JournalEntry entry, Guid yearId, CancellationToken cancellationToken)
    {
        if (!_touched.TryGetValue(yearId, out var sequence))
        {
            var stored = (await sequences.ListAsync(s => s.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

            // The list is untracked: reload the row so that its increment is saved.
            sequence = stored is null ? null : await sequences.GetByIdAsync(stored.Id, cancellationToken).ConfigureAwait(false);
            if (sequence is null)
            {
                sequence = new JournalNumberSequence(yearId);
                await sequences.AddAsync(sequence, cancellationToken).ConfigureAwait(false);
            }

            _touched[yearId] = sequence;
        }

        entry.AssignNumber(yearId, sequence.Next());
    }
}
