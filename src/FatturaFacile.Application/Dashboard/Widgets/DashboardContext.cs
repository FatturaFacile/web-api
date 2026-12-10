// <copyright file="DashboardContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Dashboard.Widgets;

/// <summary>
/// The clock and the currency the widgets calculate with.
/// </summary>
/// <param name="clock">The clock.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The active company.</param>
public sealed class DashboardContext(IDateTimeProvider clock, IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    /// <summary>The currency used when the company has none.</summary>
    public const string FallbackCurrency = "EUR";

    /// <summary>Gets today, in UTC.</summary>
    public DateOnly Today => DateOnly.FromDateTime(clock.UtcNow);

    /// <summary>Gets the current moment, in UTC.</summary>
    public DateTime UtcNow => clock.UtcNow;

    /// <summary>Gets the default currency of the active company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The currency code.</returns>
    public async Task<string> CurrencyAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id
            ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            : null;
        return tenant?.DefaultCurrency ?? FallbackCurrency;
    }
}
