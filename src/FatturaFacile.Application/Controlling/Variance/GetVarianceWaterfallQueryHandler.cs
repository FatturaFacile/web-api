// <copyright file="GetVarianceWaterfallQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Controlling.Common;
using MediatR;

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>Handles <see cref="GetVarianceWaterfallQuery"/>.</summary>
/// <param name="reader">The reader.</param>
/// <param name="clock">The clock.</param>
public sealed class GetVarianceWaterfallQueryHandler(VarianceReader reader, TimeProvider clock) : IRequestHandler<GetVarianceWaterfallQuery, WaterfallDto>
{
    /// <inheritdoc/>
    public Task<WaterfallDto> Handle(GetVarianceWaterfallQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Filter, cancellationToken);
    }

    private async Task<WaterfallDto> HandleCoreAsync(VarianceFilter filter, CancellationToken cancellationToken)
    {
        var budget = await reader.PlanAsync(filter.BudgetId, cancellationToken).ConfigureAwait(false) ?? throw ControllingErrors.BudgetPlanNotFound();
        var forecast = await reader.PlanAsync(filter.ForecastId, cancellationToken).ConfigureAwait(false);
        var mode = filter.PeriodMode ?? VarianceContract.YearToDate;
        var month = string.IsNullOrWhiteSpace(filter.Month)
            ? forecast?.CutoffMonth ?? clock.GetUtcNow().Month
            : int.Parse(filter.Month, CultureInfo.InvariantCulture);
        var full = string.Equals(mode, VarianceContract.FullYear, StringComparison.Ordinal);
        List<int> toDate = [.. Enumerable.Range(1, month)];
        var months = mode switch
        {
            VarianceContract.Monthly => [month],
            VarianceContract.FullYear => [.. Enumerable.Range(1, 12)],
            _ => toDate,
        };
        var planned = await reader.PlanBridgeAsync(budget, months, cancellationToken).ConfigureAwait(false);
        var ledgerMonths = full ? toDate : months;
        var actual = full && forecast is not null
            ? await reader.PlanBridgeAsync(forecast, months, cancellationToken).ConfigureAwait(false)
            : await reader.LedgerBridgeAsync(budget.FiscalYear, ledgerMonths, cancellationToken).ConfigureAwait(false);
        var (steps, residual) = VarianceCalculator.Bridge(planned, actual);
        return new WaterfallDto
        {
            BudgetId = budget.Id,
            ForecastId = forecast?.Id,
            PeriodMode = mode,
            Month = month,
            Budget = planned,
            Actual = actual,
            Steps = steps,
            ResidualAdjustment = residual,
        };
    }
}
