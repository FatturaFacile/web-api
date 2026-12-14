// <copyright file="CreditEnforcement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// Decides whether a customer may receive one more order or delivery note under its credit limit (Laravel
/// "CreditEnforcementService"), using the domain credit policy: the limit, the overdue rule, the credit hold and the
/// overrides.
/// </summary>
/// <param name="catalog">The limits and overrides.</param>
/// <param name="exposure">The exposure calculator.</param>
/// <param name="profiles">The credit profiles.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class CreditEnforcement(
    CreditLimitCatalog catalog,
    CreditExposureCalculator exposure,
    IRepository<CustomerCreditProfile> profiles,
    ITenantCalendar calendar,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Evaluates the credit of a customer for a new document.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="scope">The kind of document (order or delivery note).</param>
    /// <param name="additional">The amount the document adds to the exposure.</param>
    /// <param name="excludeOrderId">An order to leave out of the exposure (the one being checked).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decision; its reason lists the breaches.</returns>
    public Task<CreditDecision> EvaluateAsync(Guid customerId, CreditScope scope, decimal additional, Guid? excludeOrderId, CancellationToken cancellationToken) =>
        EvaluateAsync(customerId, scope, additional, excludeOrderId, profileOverride: null, cancellationToken);

    /// <summary>
    /// Evaluates the credit of a customer for a new document using an optional already-loaded profile.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="scope">The kind of document (order or delivery note).</param>
    /// <param name="additional">The amount the document adds to the exposure.</param>
    /// <param name="excludeOrderId">An order to leave out of the exposure (the one being checked).</param>
    /// <param name="profileOverride">An optional in-memory or staged profile to use instead of querying the repository.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decision; its reason lists the breaches.</returns>
    public async Task<CreditDecision> EvaluateAsync(
        Guid customerId,
        CreditScope scope,
        decimal additional,
        Guid? excludeOrderId,
        CustomerCreditProfile? profileOverride,
        CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var limit = await catalog.EffectiveAsync(customerId, today, cancellationToken).ConfigureAwait(false);
        var profile = profileOverride ?? (await profiles.ListAsync(p => p.CustomerId == customerId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var onHold = profile?.IsCreditHold ?? false;
        if (limit is null && !onHold)
        {
            return CreditDecisionPolicy.Evaluate(CreditExposure.Empty, limit: null, onHold: false, scope, additional, [], clock.UtcNow);
        }

        var figures = await exposure.CalculateAsync(customerId, today, excludeOrderId, synchronize: true, cancellationToken).ConfigureAwait(false);
        var overrides = (await catalog.ActiveOverridesAsync(customerId, clock.UtcNow, cancellationToken).ConfigureAwait(false))
            .Select(o => o.ToCalculatorOverride());
        var decision = CreditDecisionPolicy.Evaluate(figures, limit?.ToCalculatorLimit(), onHold, scope, additional, overrides, clock.UtcNow);
        return decision.Breaches.Count == 0
            ? decision
            : decision with { Reason = Reasons(decision, figures, profile) };
    }

    private static string Reasons(CreditDecision decision, CreditExposure figures, CustomerCreditProfile? profile)
    {
        List<string> reasons = [];
        foreach (var breach in decision.Breaches)
        {
            reasons.Add(breach switch
            {
                CreditBreach.OverLimit => $"The exposure {ReceivablesText.Money(decision.Exposure)} exceeds the credit limit {ReceivablesText.Money(decision.Limit)}.",
                CreditBreach.OverdueDays => $"The oldest overdue invoice is {figures.MaxDaysPastDue.ToString(CultureInfo.InvariantCulture)} days past due; {ReceivablesText.Money(figures.OverdueAmount)} is overdue.",
                _ => string.IsNullOrWhiteSpace(profile?.HoldReason) ? "The customer is on credit hold." : profile.HoldReason,
            });
        }

        return string.Join(' ', reasons);
    }
}
