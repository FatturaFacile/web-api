// <copyright file="ReportService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Application.LiquidityPlanning.Forecast;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>
/// The board and bank report (Laravel "ReportService"): the overview of the forecast and the sections aligned with the EBA Guidelines
/// on loan origination and monitoring (cash flow sustainability, debt service capacity, capital adequacy, leverage, stress resilience
/// and governance oversight), each with a status and the key of a translated summary the client prints.
/// </summary>
/// <param name="forecast">The forecast.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class ReportService(ForecastService forecast, IRepository<Tenant> tenants, ITenantProvider tenantProvider, IDateTimeProvider clock)
{
    private const int StressHorizonIndex = 3;

    /// <summary>Builds the report.</summary>
    /// <param name="levers">The levers of the scenario; null for the baseline only.</param>
    /// <param name="asOf">The first day; today when null.</param>
    /// <param name="scenarioInfo">The saved scenario the levers come from, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public async Task<ReportDto> BuildAsync(Levers? levers, DateOnly? asOf, ScenarioInfoDto? scenarioInfo, CancellationToken cancellationToken)
    {
        var overview = await forecast.OverviewAsync(levers, asOf, scenarioInfo, cancellationToken).ConfigureAwait(false);
        var stress = await forecast.CoreAsync(ScenarioPreset.All[0].Levers, asOf, cancellationToken).ConfigureAwait(false);
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var baseline = overview.Indicators.Baseline;
        var stressed = stress.ScenarioIndicators ?? stress.BaselineIndicators;
        var stressHorizon = (stress.Scenario?.Horizons ?? stress.Baseline.Horizons)[StressHorizonIndex];
        var currency = overview.Currency;
        var dscr = baseline.Dscr;
        var capital = baseline.Capital;
        var pfn = baseline.Pfn;
        var liquidity = baseline.Liquidity;
        var horizon180 = overview.Horizons[StressHorizonIndex].Baseline;
        var critical = overview.Alerts.Any(a => string.Equals(a.Severity, "critical", StringComparison.Ordinal));
        IReadOnlyList<ReportSectionDto> sections =
        [
            Section("cash_flow_sustainability", liquidity.Status switch { "negative" => "critical", "watch" => "watch", _ => "ok" }, "lpApi.eba.cash_flow." + liquidity.Status, Fill(("closing", horizon180.ClosingBalance), ("min", horizon180.MinBalance), ("min_date", horizon180.MinDate), ("date", liquidity.FirstNegativeDate ?? "-"), ("currency", currency))),
            Section("debt_service_capacity", dscr.Status switch { "critical" => "critical", "warning" => "watch", _ => "ok" }, "lpApi.eba.dscr." + dscr.Status, Fill(("value", dscr.Value ?? "-"), ("operating", dscr.OperatingCashFlow), ("service", dscr.DebtService.Total), ("currency", currency))),
            Section("capital_adequacy", capital.Status switch { "ok" => "ok", "watch" => "watch", _ => "critical" }, "lpApi.eba.capital." + (capital.Configured ? capital.Status : "not_configured"), Fill(("equity", capital.NetEquity), ("capital", capital.ShareCapital ?? "-"), ("coverage", capital.CoveragePercent ?? "-"), ("regime", capital.Regime), ("currency", currency))),
            Section("leverage", pfn.Status switch { "breach" => "critical", "watch" => "watch", _ => "ok" }, "lpApi.eba.leverage." + pfn.Status, Fill(("pfn", pfn.Pfn), ("ebitda", pfn.Ebitda), ("ratio", pfn.PfnEbitda ?? "-"), ("currency", currency))),
            Section("stress_resilience", StressStatus(stressHorizon, stressed), "lpApi.eba.stress.summary", Fill(("closing", stressHorizon.ClosingBalance), ("min", stressHorizon.MinBalance), ("dscr", stressed.Dscr.Value ?? "-"), ("currency", currency))),
            Section("governance_oversight", GovernanceStatus(overview.Alerts.Count, critical), "lpApi.eba.governance.summary", Fill(("alerts", overview.Alerts.Count.ToString(CultureInfo.InvariantCulture)))),
        ];
        return new ReportDto
        {
            GeneratedAt = new DateTimeOffset(clock.UtcNow).ToString("yyyy-MM-ddTHH:mm:sszzz", CultureInfo.InvariantCulture),
            Company = new ReportCompanyDto { Name = string.IsNullOrWhiteSpace(tenant?.LegalName) ? tenant?.Name ?? string.Empty : tenant.LegalName, TaxId = tenant?.VatNumber },
            AsOf = overview.AsOf,
            Currency = currency,
            Jurisdiction = overview.Jurisdiction,
            Overview = overview,
            Eba = new EbaDto { Sections = sections },
        };
    }

    private static string StressStatus(HorizonSummaryDto horizon, IndicatorsDto stressed) => decimal.Parse(horizon.MinBalance, CultureInfo.InvariantCulture) switch
    {
        < 0m => "critical",
        _ when string.Equals(stressed.Dscr.Status, "critical", StringComparison.Ordinal) => "watch",
        _ => "ok",
    };

    private static string GovernanceStatus(int alerts, bool critical) => (alerts, critical) switch
    {
        (0, _) => "ok",
        (_, true) => "critical",
        _ => "watch",
    };

    private static ReportSectionDto Section(string key, string status, string summaryKey, IReadOnlyDictionary<string, string> values) =>
        new() { Key = key, TitleKey = "lpApi.eba." + key, Status = status, SummaryKey = summaryKey, Params = values };

    private static Dictionary<string, string> Fill(params (string Name, string Value)[] pairs) =>
        pairs.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);
}
