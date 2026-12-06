// <copyright file="BlockedCustomerFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Finds the customers a new order would be refused for: the customers with a credit limit in force or on credit hold whose
/// credit decision blocks (Laravel "ReceivablesDashboardService").
/// </summary>
/// <param name="limits">The credit limits.</param>
/// <param name="profiles">The credit profiles.</param>
/// <param name="enforcement">The credit policy.</param>
public sealed class BlockedCustomerFinder(
    IRepository<CreditLimit> limits,
    IRepository<CustomerCreditProfile> profiles,
    CreditEnforcement enforcement)
{
    /// <summary>
    /// Lists the blocked customers.
    /// </summary>
    /// <param name="today">The reference day of the limits.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The blocked customers with the reason, the exposure and the limit.</returns>
    public async Task<IReadOnlyList<BlockedCustomerDto>> FindAsync(DateOnly today, CancellationToken cancellationToken)
    {
        var limited = (await limits.ListAsync(l => l.IsActive, cancellationToken).ConfigureAwait(false))
            .Where(l => l.IsEffectiveOn(today))
            .Select(l => l.CustomerId);
        var held = (await profiles.ListAsync(p => p.IsCreditHold, cancellationToken).ConfigureAwait(false)).Select(p => p.CustomerId);
        List<BlockedCustomerDto> blocked = [];
        foreach (var customerId in limited.Concat(held).Distinct())
        {
            var decision = await enforcement.EvaluateAsync(customerId, CreditScope.Order, 0m, excludeOrderId: null, cancellationToken).ConfigureAwait(false);
            if (decision.Blocks)
            {
                blocked.Add(new BlockedCustomerDto(customerId, decision.Reason, decision.Exposure, decision.Limit));
            }
        }

        return blocked;
    }
}
