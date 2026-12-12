// <copyright file="GetLiquidityForecastQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Forecasts;

/// <summary>
/// Handles <see cref="GetLiquidityForecastQuery"/>: reads the cash and the expected flows once and projects them under each scenario.
/// A requested code that no stored scenario carries is projected as the baseline under that code.
/// </summary>
/// <param name="reader">The reader of the cash and of the expected flows.</param>
/// <param name="scenarios">The stored scenarios.</param>
/// <param name="accountingCurrency">The accounting currency of the tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class GetLiquidityForecastQueryHandler(LiquidityFlowReader reader, IRepository<ForecastScenario> scenarios, AccountingCurrency accountingCurrency, IDateTimeProvider clock)
    : IRequestHandler<GetLiquidityForecastQuery, LiquidityForecastDto>
{
    /// <inheritdoc/>
    public Task<LiquidityForecastDto> Handle(GetLiquidityForecastQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal? ParseMinimum(string? text) =>
        string.IsNullOrEmpty(text) ? null : Math.Round(decimal.Parse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture), 2, MidpointRounding.AwayFromZero);

    private async Task<LiquidityForecastDto> HandleCoreAsync(GetLiquidityForecastQuery query, CancellationToken cancellationToken)
    {
        var start = DateOnly.FromDateTime(clock.UtcNow);
        var horizon = string.IsNullOrEmpty(query.HorizonDays) ? GetLiquidityForecastQuery.DefaultHorizonDays : int.Parse(query.HorizonDays, CultureInfo.InvariantCulture);
        var end = start.AddDays(horizon);
        var currency = string.IsNullOrEmpty(query.Currency)
            ? await accountingCurrency.CodeAsync(cancellationToken).ConfigureAwait(false)
            : query.Currency.ToUpperInvariant();
        var minimum = ParseMinimum(query.MinimumBalance);
        var opening = await reader.OpeningCashAsync(currency, cancellationToken).ConfigureAwait(false);
        var flows = await reader.FlowsAsync(currency, start, end, cancellationToken).ConfigureAwait(false);
        var chosen = await ChooseAsync(query.Scenarios, cancellationToken).ConfigureAwait(false);
        var projections = chosen.Select(scenario => LiquidityProjector.Project(scenario, flows, opening, start, end, minimum)).ToList();
        return new LiquidityForecastDto(start, end, currency, opening, minimum, projections);
    }

    private async Task<IReadOnlyList<LiquidityScenario>> ChooseAsync(IReadOnlyList<string> requested, CancellationToken cancellationToken)
    {
        if (requested.Count == 0)
        {
            return [LiquidityScenario.Baseline()];
        }

        var codes = requested.Distinct(StringComparer.Ordinal).ToList();
        var stored = (await scenarios.ListAsync(s => codes.Contains(s.Code), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Code, StringComparer.Ordinal);
        return [.. codes.Select(code => stored.TryGetValue(code, out var scenario) ? LiquidityScenario.Of(scenario) : LiquidityScenario.Baseline(code))];
    }
}
