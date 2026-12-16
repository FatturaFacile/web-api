// <copyright file="ForecastService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.LiquidityPlanning.Alerts;
using FatturaFacile.Application.LiquidityPlanning.Common;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>
/// The rolling cash forecast of the tenant (Laravel "ForecastService"): opening cash, the flows of the three reliability tiers read
/// from the ledgers and the manual items, the baseline projection and the what-if projection, the horizon summaries (30, 60, 90 and
/// 180 days) and the crisis indicators of both. Computed on request from the live records; nothing but the alerts is stored.
/// </summary>
/// <param name="sources">The flow sources.</param>
/// <param name="settings">The settings reader.</param>
/// <param name="currency">The accounting currency of the tenant.</param>
/// <param name="position">The ledger position reader.</param>
/// <param name="openingCash">The opening cash reader.</param>
/// <param name="openAlerts">The open alerts reader.</param>
/// <param name="clock">The clock.</param>
public sealed class ForecastService(
    IEnumerable<IForecastFlowSource> sources,
    LiquiditySettingsReader settings,
    AccountingCurrency currency,
    LedgerPositionReader position,
    OpeningCashReader openingCash,
    OpenAlertsReader openAlerts,
    IDateTimeProvider clock)
{
    /// <summary>Builds the overview: the baseline, the scenario given by its levers, the horizons, the indicators and the open alerts.</summary>
    /// <param name="levers">The levers of the scenario; null for the baseline only.</param>
    /// <param name="asOf">The first day; today when null.</param>
    /// <param name="scenarioInfo">The saved scenario the levers come from, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overview.</returns>
    public async Task<OverviewDto> OverviewAsync(Levers? levers, DateOnly? asOf, ScenarioInfoDto? scenarioInfo, CancellationToken cancellationToken)
    {
        var core = await CoreAsync(levers, asOf, cancellationToken).ConfigureAwait(false);
        var alerts = await openAlerts.ReadAsync(cancellationToken).ConfigureAwait(false);
        var scenario = core.Scenario;
        return new OverviewDto
        {
            AsOf = ProjectionBuilder.Iso(core.Start),
            Currency = core.Currency,
            Jurisdiction = core.Settings.Jurisdiction,
            OpeningCash = LiquidityFormat.Money(core.Opening.Total),
            Accounts = core.Opening.Accounts,
            Baseline = core.Baseline.Dto,
            Scenario = scenario?.Dto,
            ScenarioInfo = scenario is null ? null : (scenarioInfo ?? new ScenarioInfoDto()) with { Levers = levers?.ToDto() },
            Horizons = [.. core.Baseline.Horizons.Select((summary, index) => new HorizonDto { Days = summary.Days, Baseline = summary, Scenario = scenario?.Horizons[index] })],
            Indicators = new IndicatorPairDto { Baseline = core.BaselineIndicators, Scenario = core.ScenarioIndicators },
            Alerts = alerts,
        };
    }

    /// <summary>Computes the baseline and, with active levers, the scenario, without presentation.</summary>
    /// <param name="levers">The levers of the scenario; null for the baseline only.</param>
    /// <param name="asOf">The first day; today when null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The computation.</returns>
    public async Task<ForecastCore> CoreAsync(Levers? levers, DateOnly? asOf, CancellationToken cancellationToken)
    {
        var start = asOf ?? DateOnly.FromDateTime(clock.UtcNow);
        var current = await settings.CurrentAsync(cancellationToken).ConfigureAwait(false);
        var code = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        var opening = await openingCash.ReadAsync(code, cancellationToken).ConfigureAwait(false);
        var context = new FlowContext(code, start, start.AddDays(ProjectionBuilder.MaxDays), current);
        List<ForecastFlow> flows = [];
        foreach (var source in sources)
        {
            flows.AddRange(await source.FlowsAsync(context, cancellationToken).ConfigureAwait(false));
        }

        var ledger = await position.ReadAsync(start, cancellationToken).ConfigureAwait(false);
        var indicatorContext = new IndicatorContext(opening.Total, start, ProjectionBuilder.MaxDays, current, ledger);
        var baseline = ProjectionBuilder.Build(opening.Total, flows, start);
        var baselineIndicators = IndicatorService.Compute(flows, baseline, indicatorContext);
        if (levers is not { IsNeutral: false })
        {
            return new ForecastCore(start, code, current, opening, baseline, baselineIndicators, Scenario: null, ScenarioIndicators: null);
        }

        var changed = ScenarioApplier.Apply(flows, levers, start);
        var scenario = ProjectionBuilder.Build(opening.Total, changed, start);
        var delta = IndicatorService.AnnualDelta(flows, changed, ProjectionBuilder.MaxDays);
        return new ForecastCore(start, code, current, opening, baseline, baselineIndicators, scenario, IndicatorService.Compute(changed, scenario, indicatorContext, delta));
    }
}
