// <copyright file="GetSensitivityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.FxHedging.Exposure;
using FatturaFacile.Domain.FxHedging;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Sensitivity;

/// <summary>
/// Handles <see cref="GetSensitivityQuery"/> (Laravel "SimulateFxSensitivityHandler"): the EUR/CHF, USD/CHF (any pair against the reporting currency)
/// margin sensitivity: the effect on the gross margin of the last twelve months, the result of the unhedged exposure and the variance between the
/// hedged and the unhedged position, from the live exposure matrix.
/// </summary>
/// <param name="exposure">The exposure calculator.</param>
/// <param name="sources">The positions of the company.</param>
/// <param name="rates">The rate book.</param>
/// <param name="clock">The clock.</param>
public sealed class GetSensitivityQueryHandler(FxExposureCalculator exposure, FxExposureSources sources, FxRateBook rates, IDateTimeProvider clock)
    : IRequestHandler<GetSensitivityQuery, SensitivityDto>
{
    /// <inheritdoc/>
    public Task<SensitivityDto> Handle(GetSensitivityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SensitivityDto> HandleCoreAsync(GetSensitivityQuery request, CancellationToken cancellationToken)
    {
        var asOf = FxQueryValues.Day(request.AsOf) ?? DateOnly.FromDateTime(clock.UtcNow);
        var shocks = new SortedDictionary<string, decimal>(StringComparer.Ordinal);
        foreach (var (currency, raw) in request.Shocks)
        {
            shocks[currency.ToUpperInvariant()] = FxQueryValues.Number(raw) ?? 0m;
        }

        var matrix = await exposure.ComputeAsync(asOf, FxQueryValues.Horizon(request.HorizonMonths), [.. shocks.Keys], cancellationToken).ConfigureAwait(false);
        var reporting = matrix.ReportingCurrency;
        var margins = await sources.MarginsAsync(asOf, reporting, cancellationToken).ConfigureAwait(false);
        var grossMargin = 0m;
        foreach (var (currency, margin) in margins)
        {
            if (await rates.SpotAsync(currency, reporting, asOf, cancellationToken).ConfigureAwait(false) is { } rate)
            {
                grossMargin += margin * rate;
            }
        }

        var positions = new SortedDictionary<string, FxSensitivityPosition>(StringComparer.Ordinal);
        foreach (var (currency, block) in matrix.Currencies)
        {
            if (block.IsReporting || block.ToReportingRate is not { } rate)
            {
                continue;
            }

            positions[currency] = new FxSensitivityPosition(
                block.Totals.NetExposure,
                block.Totals.ForwardCoverage,
                rate,
                margins.GetValueOrDefault(currency),
                block.Totals.HedgeRatio);
        }

        var (rows, totals) = FxSensitivityCalculator.Simulate(positions, shocks, grossMargin);
        return new SensitivityDto
        {
            AsOf = asOf,
            ReportingCurrency = reporting,
            Shocks = shocks,
            Presets = FxHedgingDefaults.SensitivityPresets,
            Currencies = rows,
            Totals = totals,
        };
    }
}
