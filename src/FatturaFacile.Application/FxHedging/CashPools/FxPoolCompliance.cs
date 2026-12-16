// <copyright file="FxPoolCompliance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>
/// The safe harbour status of the lending and the borrowing rate of every participant (Laravel "CashPoolService::poolCompliance"). The principal of a
/// leg is the intercompany balance when it has the direction of the leg, otherwise a notional unit, so the status is known before any money moves.
/// </summary>
/// <param name="reader">The pool reader.</param>
/// <param name="checker">The safe harbour checker.</param>
public sealed class FxPoolCompliance(CashPoolReader reader, FxSafeHarbourChecker checker)
{
    private const decimal DayFraction = 0.0027397260m;

    /// <summary>Gets the worst of a list of statuses: breach, then missing rate, then compliant, otherwise not applicable.</summary>
    /// <param name="statuses">The statuses.</param>
    /// <returns>The worst status.</returns>
    public static string Worst(IEnumerable<string> statuses)
    {
        ArgumentNullException.ThrowIfNull(statuses);
        var list = statuses.ToList();
        foreach (var status in new[] { FxSafeHarbourStatuses.Breach, FxSafeHarbourStatuses.MissingRate, FxSafeHarbourStatuses.Compliant })
        {
            if (list.Contains(status, StringComparer.Ordinal))
            {
                return status;
            }
        }

        return FxSafeHarbourStatuses.NotApplicable;
    }

    /// <summary>Evaluates the participants of a pool.</summary>
    /// <param name="pool">The pool.</param>
    /// <param name="participants">The participants.</param>
    /// <param name="date">The day of the check.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status of every participant, by participant.</returns>
    public Task<IReadOnlyDictionary<Guid, FxParticipantCompliance>> EvaluateAsync(
        FxCashPool pool,
        IReadOnlyList<FxCashPoolParticipant> participants,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(pool);
        ArgumentNullException.ThrowIfNull(participants);
        return EvaluateCoreAsync(pool, participants, date, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, FxParticipantCompliance>> EvaluateCoreAsync(
        FxCashPool pool,
        IReadOnlyList<FxCashPoolParticipant> participants,
        DateOnly date,
        CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, FxParticipantCompliance>();
        foreach (var participant in participants)
        {
            var balance = await reader.IntercompanyBalanceAsync(participant.Id, date, cancellationToken).ConfigureAwait(false);
            var lending = await checker.CheckLegAsync(pool, participant, balance > 0m ? balance : 1m, DayFraction, date, cancellationToken).ConfigureAwait(false);
            var borrowing = await checker.CheckLegAsync(pool, participant, balance < 0m ? balance : -1m, DayFraction, date, cancellationToken).ConfigureAwait(false);
            var statuses = new[] { lending?.Verdict.Status ?? FxSafeHarbourStatuses.NotApplicable, borrowing?.Verdict.Status ?? FxSafeHarbourStatuses.NotApplicable };
            result[participant.Id] = new FxParticipantCompliance(Worst(statuses), lending?.Verdict, borrowing?.Verdict);
        }

        return result;
    }
}
