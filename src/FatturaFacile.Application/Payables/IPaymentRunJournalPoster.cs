// <copyright file="IPaymentRunJournalPoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Books the ledger entry of an executed payment run (see <see cref="PaymentRunJournalPoster"/>). The consumers depend on this abstraction.
/// </summary>
public interface IPaymentRunJournalPoster
{
    /// <summary>
    /// Books the entry of a run.
    /// </summary>
    /// <param name="run">The executed run.</param>
    /// <param name="settled">What the run settled on each supplier document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry, or <see langword="null"/> when the run paid nothing that reaches the ledger.</returns>
    public Task<Guid?> PostAsync(PayablePaymentRun run, IReadOnlyList<SettledPayable> settled, CancellationToken cancellationToken);
}
