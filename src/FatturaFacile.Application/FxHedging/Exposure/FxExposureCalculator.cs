// <copyright file="FxExposureCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>
/// Builds the monthly exposure and hedge ratio matrix of the company and converts it to the reporting currency (Laravel
/// "ComputeNetCurrencyExposureAndHedgeRatioHandler"). The sensitivity simulation reads the same matrix. A hedging position is long the buy currency
/// of a contract (its remaining notional) and short the sell currency (the remaining notional at the contract rate), in the month of maturity.
/// </summary>
/// <param name="profile">The profile of the active company.</param>
/// <param name="rates">The rate book.</param>
/// <param name="sources">The positions of the company.</param>
/// <param name="contracts">The contracts.</param>
public sealed class FxExposureCalculator(FxTenantProfile profile, FxRateBook rates, FxExposureSources sources, IRepository<FxDerivativeContract> contracts)
{
    private const decimal Percent = 100m;

    /// <summary>Computes the exposure.</summary>
    /// <param name="asOf">The day to compute for.</param>
    /// <param name="horizonMonths">The months after the first one.</param>
    /// <param name="extraCurrencies">The currencies to show beyond the default ones.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exposure.</returns>
    public Task<ExposureDto> ComputeAsync(DateOnly asOf, int horizonMonths, IReadOnlyList<string> extraCurrencies, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(extraCurrencies);
        return ComputeCoreAsync(asOf, horizonMonths, extraCurrencies, cancellationToken);
    }

    private static bool IsOutsidePolicy(ExposureRowDto row) =>
        string.Equals(row.Status, FxExposureStatuses.UnderHedged, StringComparison.Ordinal) || string.Equals(row.Status, FxExposureStatuses.OverHedged, StringComparison.Ordinal);

    private async Task<ExposureDto> ComputeCoreAsync(DateOnly asOf, int horizonMonths, IReadOnlyList<string> extraCurrencies, CancellationToken cancellationToken)
    {
        var facts = await profile.LoadAsync(cancellationToken).ConfigureAwait(false);
        var reporting = facts.ReportingCurrency;
        var items = await sources.ItemsAsync(asOf, reporting, cancellationToken).ConfigureAwait(false);
        var hedges = await HedgesAsync(cancellationToken).ConfigureAwait(false);
        var currencies = FxHedgingDefaults.Currencies.Append(reporting).Concat(extraCurrencies).Select(c => c.ToUpperInvariant()).Distinct(StringComparer.Ordinal).ToList();
        var horizon = Math.Max(FxQueryValues.MinHorizon, Math.Min(FxQueryValues.MaxHorizon, horizonMonths));
        var policy = new ExposurePolicyDto { MinRatio = FxHedgingDefaults.HedgeMinRatio, MaxRatio = FxHedgingDefaults.HedgeMaxRatio };
        var matrix = FxExposureMatrixBuilder.Build(items, hedges, asOf, horizon, reporting, currencies, policy);

        var net = 0m;
        var coverage = 0m;
        var uncovered = 0m;
        var absNet = 0m;
        var covered = 0m;
        var alerts = new List<ExposureAlertDto>();
        var missing = new List<string>();
        var blocks = new SortedDictionary<string, ExposureCurrencyDto>(StringComparer.Ordinal);
        foreach (var (code, block) in matrix.Currencies)
        {
            var rate = await rates.SpotAsync(code, reporting, asOf, cancellationToken).ConfigureAwait(false);
            blocks[code] = block with { ToReportingRate = rate };
            if (rate is null)
            {
                missing.Add(code);
            }

            alerts.AddRange(block.Rows.Where(IsOutsidePolicy).Select(r => new ExposureAlertDto
            {
                Currency = code,
                Month = r.Month,
                Status = r.Status,
                HedgeRatio = r.HedgeRatio,
                NetExposure = r.NetExposure,
                UncoveredExposure = r.UncoveredExposure,
            }));
            if (block.IsReporting || rate is not { } factor)
            {
                continue;
            }

            net += block.Totals.NetExposure * factor;
            coverage += block.Totals.ForwardCoverage * factor;
            uncovered += block.Totals.UncoveredExposure * factor;
            foreach (var row in block.Rows)
            {
                absNet += Math.Abs(row.NetExposure) * factor;
                var opposite = (row.NetExposure < 0m && row.ForwardCoverage > 0m) || (row.NetExposure > 0m && row.ForwardCoverage < 0m);
                if (opposite)
                {
                    covered += Math.Min(Math.Abs(row.ForwardCoverage), Math.Abs(row.NetExposure)) * factor;
                }
            }
        }

        return new ExposureDto
        {
            AsOf = asOf,
            ReportingCurrency = reporting,
            Months = matrix.Months,
            Currencies = blocks,
            Summary = new ExposureSummaryDto
            {
                NetExposureReporting = FxFormat.Money(net),
                ForwardCoverageReporting = FxFormat.Money(coverage),
                UncoveredExposureReporting = FxFormat.Money(uncovered),
                HedgeRatioOverall = absNet == 0m ? null : Math.Round(covered / absNet * Percent, 2, MidpointRounding.AwayFromZero),
                CurrenciesWithoutRate = missing,
            },
            Policy = policy,
            Alerts = alerts,
        };
    }

    private async Task<IReadOnlyList<FxHedgePosition>> HedgesAsync(CancellationToken cancellationToken)
    {
        string[] active = [FxContractStatuses.Active, FxContractStatuses.PartiallyAllocated];
        var rows = await contracts.ListAsync(c => active.Contains(c.Status) && c.HedgePurpose != FxHedgePurposes.SpeculativeNonHedge, cancellationToken).ConfigureAwait(false);
        var positions = new List<FxHedgePosition>();
        foreach (var contract in rows)
        {
            var remaining = contract.NotionalAmount - contract.SettledNotional;
            if (remaining <= 0m)
            {
                continue;
            }

            positions.Add(new FxHedgePosition(contract.BuyCurrency, contract.MaturityDate, remaining));
            positions.Add(new FxHedgePosition(contract.SellCurrency, contract.MaturityDate, -(remaining * contract.ForwardStrikeRate)));
        }

        return positions;
    }
}
