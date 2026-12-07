// <copyright file="IGrIrJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.GrIrClosings;

/// <summary>
/// Books the ledger entries of a GR/IR closing (see <see cref="GrIrJournalPoster"/>). The consumers depend on this abstraction.
/// </summary>
public interface IGrIrJournalPoster
{
    /// <summary>
    /// Books the accrual of a closing.
    /// </summary>
    /// <param name="run">The closing.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when the closing accrues nothing.</returns>
    public Task<Guid?> PostAccrualAsync(GrIrClosingRun run, CancellationToken cancellationToken);

    /// <summary>
    /// Books the reversal of the accrual of a closing.
    /// </summary>
    /// <param name="run">The closing.</param>
    /// <param name="date">The day of the reversal.</param>
    /// <param name="reason">The reason, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reversal entry, or <see langword="null"/> when the accrual was never booked.</returns>
    public Task<Guid?> PostReversalAsync(GrIrClosingRun run, DateOnly date, string? reason, CancellationToken cancellationToken);
}
