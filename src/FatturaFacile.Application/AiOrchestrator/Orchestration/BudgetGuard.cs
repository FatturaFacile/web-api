// <copyright file="BudgetGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiOrchestrator.Common;
using FatturaFacile.Domain.AiOrchestrator;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AiOrchestrator.Orchestration;

/// <summary>
/// The spend of the current calendar month of a company, summed from the telemetry (Laravel "BudgetGuard"). Rows booked in another
/// currency than the budget one are converted, so that a change of the budget currency in the middle of the month does not reset the
/// meter.
/// </summary>
/// <param name="telemetry">The telemetry repository.</param>
/// <param name="clock">The clock.</param>
public sealed class BudgetGuard(IRepository<AiInvocationTelemetry> telemetry, IDateTimeProvider clock)
{
    /// <summary>Gets what the company spent this month.</summary>
    /// <param name="currency">The currency of the budget.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The amount in the currency, with six decimals of precision.</returns>
    public async Task<decimal> MonthSpendAsync(string currency, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var rows = await telemetry.ListAsync(t => t.CreatedAt >= monthStart, cancellationToken).ConfigureAwait(false);
        return Math.Round(rows.Sum(r => OrchestratorDefaults.Convert(r.EstimatedCost, r.Currency, currency)), 6, MidpointRounding.AwayFromZero);
    }

    /// <summary>Determines whether the monthly budget is spent.</summary>
    /// <param name="currency">The currency of the budget.</param>
    /// <param name="cap">The monthly budget, or <see langword="null"/> for none.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns><see langword="true"/> when a budget is set and the spend reached it.</returns>
    public async Task<bool> IsExceededAsync(string currency, decimal? cap, CancellationToken cancellationToken) =>
        cap is > 0m && await MonthSpendAsync(currency, cancellationToken).ConfigureAwait(false) >= cap.Value;
}
