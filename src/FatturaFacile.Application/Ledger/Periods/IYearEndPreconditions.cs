// <copyright file="IYearEndPreconditions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// What has to be finished before a period or year is closed.
/// </summary>
public interface IYearEndPreconditions
{
    /// <summary>
    /// Reads the controlled subledgers (receivables, payables, inventory, fixed assets) that are not closed in every given period.
    /// </summary>
    /// <param name="periods">The periods.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open modules.</returns>
    public Task<IReadOnlyList<string>> OpenSubledgersAsync(IReadOnlyList<FiscalPeriod> periods, CancellationToken cancellationToken);

    /// <summary>
    /// Tells whether open items in foreign currency at a day still wait for their revaluation.
    /// </summary>
    /// <param name="date">The day, normally the last one of the fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when the revaluation is missing.</returns>
    public Task<bool> IsRevaluationPendingAsync(DateOnly date, CancellationToken cancellationToken);
}
