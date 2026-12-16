// <copyright file="GetVarianceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using MediatR;

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>Handles <see cref="GetVarianceQuery"/>.</summary>
/// <param name="reader">The reader.</param>
/// <param name="clock">The clock.</param>
public sealed class GetVarianceQueryHandler(VarianceReader reader, TimeProvider clock) : IRequestHandler<GetVarianceQuery, VarianceReportDto>
{
    /// <inheritdoc/>
    public Task<VarianceReportDto> Handle(GetVarianceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Filter, cancellationToken);
    }

    private static int? Number(string? text) => string.IsNullOrWhiteSpace(text) ? null : int.Parse(text, CultureInfo.InvariantCulture);

    private static VarianceRowDto Row(
        string key,
        string label,
        IReadOnlyList<IReadOnlyDictionary<string, VarianceFigureDto>> sources)
    {
        var figures = sources.Select(s => s.GetValueOrDefault(key) ?? VarianceCalculator.Empty).ToList();
        var variance = figures[0].Margin - figures[1].Margin;
        return new VarianceRowDto
        {
            Key = key,
            Label = label,
            Actual = figures[0],
            Budget = figures[1],
            Forecast = figures[2],
            PriorYear = figures[3],
            Eac = figures[4],
            Variance = variance,
            VariancePercent = Common.ControllingMath.Percent(variance, Math.Abs(figures[1].Margin)),
            Favorable = variance >= 0m,
        };
    }

    private async Task<VarianceReportDto> HandleCoreAsync(VarianceFilter filter, CancellationToken cancellationToken)
    {
        var group = filter.GroupBy ?? VarianceContract.Nature;
        var mode = filter.PeriodMode ?? VarianceContract.YearToDate;
        var today = clock.GetUtcNow();
        var budget = await reader.PlanAsync(filter.BudgetId, cancellationToken).ConfigureAwait(false);
        var forecast = await reader.PlanAsync(filter.ForecastId, cancellationToken).ConfigureAwait(false);
        var year = Number(filter.FiscalYear) ?? budget?.FiscalYear ?? today.Year;
        var month = Number(filter.Month) ?? forecast?.CutoffMonth ?? today.Month;
        List<int> toDate = [.. Enumerable.Range(1, month)];
        List<int> wholeYear = [.. Enumerable.Range(1, 12)];
        var months = mode switch
        {
            VarianceContract.Monthly => [month],
            VarianceContract.FullYear => wholeYear,
            _ => toDate,
        };

        var full = string.Equals(mode, VarianceContract.FullYear, StringComparison.Ordinal);
        var actual = await reader.ActualsAsync(year, full ? toDate : months, group, cancellationToken).ConfigureAwait(false);
        var prior = await reader.ActualsAsync(year - 1, months, group, cancellationToken).ConfigureAwait(false);
        var planned = await reader.PlanFiguresAsync(budget, months, group, cancellationToken).ConfigureAwait(false);
        var projected = await reader.PlanFiguresAsync(forecast, months, group, cancellationToken).ConfigureAwait(false);
        var estimate = await reader.PlanFiguresAsync(forecast, wholeYear, group, cancellationToken).ConfigureAwait(false);
        if (full)
        {
            // Actual to date plus the budget of the open months, unless the forecast already holds the estimate of the year.
            actual = forecast is not null
                ? estimate
                : VarianceCalculator.Add(actual, await reader.PlanFiguresAsync(budget, wholeYear[month..], group, cancellationToken).ConfigureAwait(false));
        }

        List<string> keys = [.. actual.Keys.Concat(planned.Keys).Concat(projected.Keys).Concat(prior.Keys).Distinct(StringComparer.Ordinal)];
        var names = await reader.LabelsAsync(group, keys, cancellationToken).ConfigureAwait(false);
        List<IReadOnlyDictionary<string, VarianceFigureDto>> sources = [actual, planned, projected, prior, estimate];
        List<VarianceRowDto> rows = [.. keys.Select(k => Row(k, names[k], sources)).OrderBy(r => r.Label, StringComparer.Ordinal).ThenBy(r => r.Key, StringComparer.Ordinal)];
        return new VarianceReportDto
        {
            GroupBy = group,
            PeriodMode = mode,
            FiscalYear = year,
            Month = month,
            BudgetId = budget?.Id,
            ForecastId = forecast?.Id,
            Data = rows,
            Totals = new VarianceTotalsDto(
                rows.Sum(r => r.Actual.Margin),
                rows.Sum(r => r.Budget.Margin),
                rows.Sum(r => r.Forecast.Margin),
                rows.Sum(r => r.PriorYear.Margin),
                rows.Sum(r => r.Eac.Margin)),
        };
    }
}
