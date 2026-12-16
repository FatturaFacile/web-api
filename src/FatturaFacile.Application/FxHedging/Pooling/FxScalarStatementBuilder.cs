// <copyright file="FxScalarStatementBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.CashPools;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>
/// Builds the scalar statement (estratto conto scalare) of the intercompany current account of a participant by the Hamburg method (Laravel
/// "ScalarStatementService"): the movements by value date, the credit and debit numbers of the period and the interest at the lending and the borrowing
/// rate of the pool.
/// </summary>
/// <param name="reader">The pool reader.</param>
public sealed class FxScalarStatementBuilder(CashPoolReader reader)
{
    /// <summary>Builds the statement of a participant.</summary>
    /// <param name="pool">The pool.</param>
    /// <param name="participant">The participant.</param>
    /// <param name="from">The first day of the period.</param>
    /// <param name="to">The last day of the period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    public Task<FxScalarStatement> BuildAsync(FxCashPool pool, FxCashPoolParticipant participant, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pool);
        ArgumentNullException.ThrowIfNull(participant);
        return BuildCoreAsync(pool, participant, from, to, cancellationToken);
    }

    private async Task<FxScalarStatement> BuildCoreAsync(FxCashPool pool, FxCashPoolParticipant participant, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var opening = await reader.IntercompanyBalanceAsync(participant.Id, from.AddDays(-1), cancellationToken).ConfigureAwait(false);
        var movements = await reader.MovementsAsync(participant.Id, from, to, cancellationToken).ConfigureAwait(false);
        var creditRate = FxRateRule.Parse(pool.LendingRateRule).Effective();
        var debitRate = FxRateRule.Parse(pool.BorrowingRateRule).Effective();
        var result = FxHamburgCalculator.Statement(
            [.. movements.Select(m => new FxScalarMovement(m.ValueDate, m.BalanceAfter))],
            opening,
            from,
            to,
            pool.DayCountConvention,
            creditRate,
            debitRate);
        return new FxScalarStatement(participant, from, to, opening, movements, creditRate, debitRate, result);
    }
}
