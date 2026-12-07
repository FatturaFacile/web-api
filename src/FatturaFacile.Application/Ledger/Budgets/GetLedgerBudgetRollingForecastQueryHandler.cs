// <copyright file="GetLedgerBudgetRollingForecastQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Ledger;
using MediatR;

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// Handles <see cref="GetLedgerBudgetRollingForecastQuery"/>.
/// </summary>
/// <param name="store">The budget store.</param>
/// <param name="forecast">The forecast service.</param>
/// <param name="clock">The clock, for the default "as of" period.</param>
public sealed class GetLedgerBudgetRollingForecastQueryHandler(LedgerBudgetStore store, BudgetForecastService forecast, IDateTimeProvider clock)
    : IRequestHandler<GetLedgerBudgetRollingForecastQuery, BudgetForecastDto>
{
    /// <inheritdoc/>
    public Task<BudgetForecastDto> Handle(GetLedgerBudgetRollingForecastQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BudgetForecastDto> HandleCoreAsync(GetLedgerBudgetRollingForecastQuery query, CancellationToken cancellationToken)
    {
        var budget = await store.GetAsync(query.Id, cancellationToken).ConfigureAwait(false);
        var asOf = Math.Clamp(query.AsOfPeriod ?? clock.UtcNow.Month, 0, LedgerBudgetLine.LastPeriod);
        return await forecast.BuildAsync(budget, asOf, query.Method, cancellationToken).ConfigureAwait(false);
    }
}
