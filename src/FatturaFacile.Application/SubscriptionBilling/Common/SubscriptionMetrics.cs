// <copyright file="SubscriptionMetrics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The SaaS metrics of the subscriptions (Laravel "SubscriptionMetricsService"): the MRR of the active and past due subscriptions (trials,
/// pauses and closed ones excluded) and the ARR, the movements of the MRR in a window read from the versions (new, expansion, contraction,
/// churn, reactivation), the customer and revenue churn, the ARPA and the LTV (ARPA over the monthly customer churn).
/// </summary>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="versions">The subscription versions.</param>
public sealed class SubscriptionMetrics(IRepository<Subscription> subscriptions, IRepository<SubscriptionVersion> versions)
{
    private const int DaysPerMonth = 30;
    private const string NewMovement = "new";
    private const string ExpansionMovement = "expansion";
    private const string ContractionMovement = "contraction";
    private const string ChurnMovement = "churn";
    private const string ReactivationMovement = "reactivation";

    private static readonly string[] NewTypes = [SubscriptionChangeTypes.Initial, SubscriptionChangeTypes.TrialConversion, SubscriptionChangeTypes.Activation];
    private static readonly string[] ChurnTypes = [SubscriptionChangeTypes.Cancellation, SubscriptionChangeTypes.Expiration, SubscriptionChangeTypes.Pause, SubscriptionChangeTypes.DunningSuspension];
    private static readonly string[] ReactivationTypes = [SubscriptionChangeTypes.Resume, SubscriptionChangeTypes.DunningResolved];

    /// <summary>Computes the metrics.</summary>
    /// <param name="asOf">The last day of the window.</param>
    /// <param name="windowDays">The days of the window.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The metrics.</returns>
    public async Task<SubscriptionMetricsDto> ComputeAsync(DateOnly asOf, int windowDays, CancellationToken cancellationToken)
    {
        var from = asOf.AddDays(-Math.Max(1, windowDays));
        var all = await subscriptions.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        var live = all.Where(s => IsCounted(s.Status)).ToList();
        var mrr = SubscriptionMoney.Round2(live.Sum(s => s.Mrr));
        var customers = live.Select(s => s.CustomerId).Distinct().Count();
        var window = await versions.ListAsync(v => v.EffectiveDate > from && v.EffectiveDate <= asOf, cancellationToken).ConfigureAwait(false);
        var movements = Movements(window);
        var net = movements.New + movements.Expansion + movements.Contraction + movements.Churn + movements.Reactivation;
        var startingMrr = SubscriptionMoney.Round2(mrr - net);

        var liveCustomers = live.Select(s => s.CustomerId).ToHashSet();
        var closed = all.Where(s => SubscriptionStatuses.Closed.Contains(s.Status, StringComparer.Ordinal) && s.CancellationEffectiveDate > from && s.CancellationEffectiveDate <= asOf).ToList();
        var lost = closed.Select(s => s.CustomerId).Where(c => !liveCustomers.Contains(c)).Distinct().Count();
        var earlier = all.Where(s => s.StartDate <= from).Select(s => s.CustomerId).ToHashSet();
        var added = live.Where(s => s.StartDate > from && s.StartDate <= asOf && !earlier.Contains(s.CustomerId)).Select(s => s.CustomerId).Distinct().Count();
        var starting = customers + lost - added;
        var customerChurn = starting > 0 ? SubscriptionMoney.Divide(lost, starting) : 0m;
        var monthlyChurn = customerChurn * SubscriptionMoney.Divide(DaysPerMonth, Math.Max(1, windowDays));
        var revenueChurn = startingMrr > 0m ? SubscriptionMoney.Divide(Math.Abs(movements.Churn + movements.Contraction), startingMrr) : 0m;
        var arpa = customers > 0 ? SubscriptionMoney.Divide(mrr, customers) : 0m;

        return new SubscriptionMetricsDto(
            asOf,
            from,
            windowDays,
            "Amounts are summed in the currency of each subscription.",
            mrr,
            SubscriptionMoney.Round2(mrr * 12m),
            live.Count,
            all.Count(s => string.Equals(s.Status, SubscriptionStatuses.Trialing, StringComparison.Ordinal)),
            customers,
            startingMrr,
            new MrrMovementsDto(SubscriptionMoney.Round2(movements.New), SubscriptionMoney.Round2(movements.Expansion), SubscriptionMoney.Round2(movements.Contraction), SubscriptionMoney.Round2(movements.Churn), SubscriptionMoney.Round2(movements.Reactivation)),
            SubscriptionMoney.Round2(net),
            lost,
            SubscriptionMoney.Round(customerChurn, 4),
            SubscriptionMoney.Round(revenueChurn, 4),
            SubscriptionMoney.Round2(arpa),
            monthlyChurn > 0m ? SubscriptionMoney.Round2(SubscriptionMoney.Divide(arpa, monthlyChurn)) : null,
            await ChurnReasonsAsync(closed, cancellationToken).ConfigureAwait(false));
    }

    private static bool IsCounted(string status) =>
        string.Equals(status, SubscriptionStatuses.Active, StringComparison.Ordinal) || string.Equals(status, SubscriptionStatuses.PastDue, StringComparison.Ordinal);

    private static MrrMovementsDto Movements(IReadOnlyList<SubscriptionVersion> window)
    {
        var moves = window.Where(v => v.MrrDelta != 0m).Select(v => (Kind: Classify(v), v.MrrDelta)).ToList();
        decimal Total(string kind) => moves.Where(m => string.Equals(m.Kind, kind, StringComparison.Ordinal)).Sum(m => m.MrrDelta);
        return new MrrMovementsDto(Total(NewMovement), Total(ExpansionMovement), Total(ContractionMovement), Total(ChurnMovement), Total(ReactivationMovement));
    }

    private static string Classify(SubscriptionVersion version)
    {
        var type = version.ChangeType;
        var fallback = version.MrrDelta > 0m ? ExpansionMovement : ContractionMovement;
        return type switch
        {
            _ when version.MrrBefore == 0m && NewTypes.Contains(type, StringComparer.Ordinal) => NewMovement,
            _ when ChurnTypes.Contains(type, StringComparer.Ordinal) => ChurnMovement,
            _ when ReactivationTypes.Contains(type, StringComparer.Ordinal) => ReactivationMovement,
            _ => fallback,
        };
    }

    private async Task<IReadOnlyList<ChurnReasonDto>> ChurnReasonsAsync(IReadOnlyList<Subscription> closed, CancellationToken cancellationToken)
    {
        if (closed.Count == 0)
        {
            return [];
        }

        var ids = closed.Select(s => s.Id).ToArray();
        var lostBySubscription = (await versions.ListAsync(
            v => ids.Contains(v.SubscriptionId) && (v.ChangeType == SubscriptionChangeTypes.Cancellation || v.ChangeType == SubscriptionChangeTypes.Expiration),
            cancellationToken).ConfigureAwait(false))
            .GroupBy(v => v.SubscriptionId)
            .ToDictionary(g => g.Key, g => Math.Abs(g.Sum(v => v.MrrDelta)));
        return
        [
            .. closed
                .GroupBy(s => string.IsNullOrEmpty(s.CancellationReasonCode) ? "unspecified" : s.CancellationReasonCode, StringComparer.Ordinal)
                .Select(g => new ChurnReasonDto(
                    g.Key,
                    g.Count(),
                    SubscriptionMoney.Round2(g.Sum(s => lostBySubscription.GetValueOrDefault(s.Id))),
                    SubscriptionMoney.Round(SubscriptionMoney.Divide(g.Count(), closed.Count), 4)))
                .OrderByDescending(r => r.LostMrr)
                .ThenByDescending(r => r.Subscriptions)
                .ThenBy(r => r.ReasonCode, StringComparer.Ordinal),
        ];
    }
}
