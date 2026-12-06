// <copyright file="CreditLimitCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// Reads the credit limits and overrides of a customer: the limit in force on a day, the history of the limits and the
/// overrides still active.
/// </summary>
/// <param name="limits">The credit limits.</param>
/// <param name="overrides">The credit overrides.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class CreditLimitCatalog(
    IRepository<CreditLimit> limits,
    IRepository<CustomerCreditOverride> overrides,
    ITenantCalendar calendar)
{
    /// <summary>
    /// Gets the limit in force for a customer on a day: the active one that started last.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="date">The day; today of the tenant when <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The limit, or <see langword="null"/> when none is in force.</returns>
    public async Task<CreditLimit?> EffectiveAsync(Guid customerId, DateOnly? date, CancellationToken cancellationToken)
    {
        var day = date ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var rows = await limits.ListAsync(l => l.CustomerId == customerId && l.IsActive, cancellationToken).ConfigureAwait(false);
        return rows
            .Where(l => l.IsEffectiveOn(day))
            .OrderByDescending(l => l.ValidFrom)
            .ThenByDescending(l => l.CreatedAt)
            .FirstOrDefault();
    }

    /// <summary>
    /// Lists the limits of a customer, the one that starts last first.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The limits.</returns>
    public async Task<IReadOnlyList<CreditLimit>> HistoryAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var rows = await limits.ListAsync(l => l.CustomerId == customerId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(l => l.ValidFrom)];
    }

    /// <summary>
    /// Lists the overrides of a customer that are not revoked and have not expired, the newest first.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="utcNow">The current time.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The active overrides.</returns>
    public async Task<IReadOnlyList<CustomerCreditOverride>> ActiveOverridesAsync(Guid customerId, DateTime utcNow, CancellationToken cancellationToken)
    {
        var rows = await overrides.ListAsync(o => o.CustomerId == customerId && o.RevokedAt == null && (o.ExpiresAt == null || o.ExpiresAt > utcNow), cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(o => o.CreatedAt)];
    }
}
