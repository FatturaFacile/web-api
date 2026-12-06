// <copyright file="CreditStatusReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Receivables;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// Builds the credit status of a customer (Laravel "CreditLimitService::status"): the limit in force, the exposure, the
/// utilization of the limit, the insured and uninsured exposure, the decision for a new order and the active overrides.
/// </summary>
/// <param name="catalog">The limits and overrides.</param>
/// <param name="exposure">The exposure calculator.</param>
/// <param name="enforcement">The credit policy.</param>
/// <param name="profiles">The credit profiles.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class CreditStatusReader(
    CreditLimitCatalog catalog,
    CreditExposureCalculator exposure,
    CreditEnforcement enforcement,
    CreditProfiles profiles,
    ITenantCalendar calendar,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Builds the credit status of a customer; the customer must exist.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The status. Nothing is saved except the synchronization of the open items.</returns>
    public async Task<CustomerCreditStatusDto> StatusAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var limit = await catalog.EffectiveAsync(customerId, today, cancellationToken).ConfigureAwait(false);
        var figures = await exposure.CalculateAsync(customerId, today, excludeOrderId: null, synchronize: true, cancellationToken).ConfigureAwait(false);
        var profile = await profiles.FindAsync(customerId, cancellationToken).ConfigureAwait(false);
        var granted = limit?.GrantedLimit ?? 0m;
        var hasLimit = granted > 0m;
        var cover = limit?.InsuredCover() ?? 0m;
        var uninsured = figures.TotalExposure > 0m ? Math.Max(0m, ReceivablesMath.Round(figures.TotalExposure - cover)) : 0m;
        var decision = await enforcement.EvaluateAsync(customerId, CreditScope.Order, 0m, excludeOrderId: null, cancellationToken).ConfigureAwait(false);
        var overrides = await catalog.ActiveOverridesAsync(customerId, clock.UtcNow, cancellationToken).ConfigureAwait(false);
        return new CustomerCreditStatusDto(
            customerId,
            today,
            limit is null ? null : ReceivableProjection.ToDto(limit),
            ReceivableProjection.ToDto(figures),
            hasLimit ? ReceivablesText.Money(ReceivablesMath.Round(figures.TotalExposure / granted * 100m)) : null,
            hasLimit ? ReceivablesText.Money(granted - figures.TotalExposure) : null,
            cover,
            uninsured,
            profile?.IsCreditHold ?? false,
            decision.Blocks,
            ReceivableProjection.ToDto(decision),
            [.. overrides.Select(ReceivableProjection.ToDto)]);
    }
}
