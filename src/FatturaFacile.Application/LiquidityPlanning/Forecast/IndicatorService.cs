// <copyright file="IndicatorService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.LiquidityPlanning.Common;
using FatturaFacile.Domain.LiquidityPlanning;

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>
/// The crisis early-warning indicators of CO 725 / 725a / 725b (Switzerland) and Art. 2086, 2446, 2447 c.c. with the CCII (Italy)
/// (Laravel "IndicatorService"): the DSCR over the horizon (operating cash flow over debt service), the capital (net equity against
/// the share capital), the PFN and PFN / EBITDA, and the liquidity (first negative day, runway and the minimum liquidity).
/// </summary>
public static class IndicatorService
{
    private const decimal WatchShare = 0.8m;
    private const int DaysPerYear = 365;

    /// <summary>Computes the indicators of a projection.</summary>
    /// <param name="flows">The flows of the horizon after the scenario.</param>
    /// <param name="projection">The projection.</param>
    /// <param name="context">The cash, the horizon, the settings and the ledger figures.</param>
    /// <param name="ebitdaDelta">The change of the yearly EBITDA a scenario causes.</param>
    /// <returns>The indicators.</returns>
    public static IndicatorsDto Compute(IReadOnlyList<ForecastFlow> flows, Projection projection, IndicatorContext context, decimal ebitdaDelta = 0m)
    {
        ArgumentNullException.ThrowIfNull(flows);
        ArgumentNullException.ThrowIfNull(projection);
        ArgumentNullException.ThrowIfNull(context);
        return new IndicatorsDto
        {
            Dscr = Dscr(flows, context),
            Capital = Capital(context.Settings, context.Position.NetEquity),
            Pfn = Pfn(context, ebitdaDelta),
            Liquidity = Liquidity(projection, context.Settings),
        };
    }

    /// <summary>Gets the change of the yearly EBITDA a scenario causes: the change of the operating cash flow of the horizon, scaled to a year.</summary>
    /// <param name="baseline">The baseline flows.</param>
    /// <param name="scenario">The scenario flows.</param>
    /// <param name="horizonDays">The length of the horizon.</param>
    /// <returns>The yearly change.</returns>
    public static decimal AnnualDelta(IReadOnlyList<ForecastFlow> baseline, IReadOnlyList<ForecastFlow> scenario, int horizonDays) =>
        (OperatingCashFlow(scenario) - OperatingCashFlow(baseline)) * DaysPerYear / horizonDays;

    /// <summary>Gets the operating cash flow of the flows: inflows less operating outflows, without capex, debt service and financing.</summary>
    /// <param name="flows">The flows.</param>
    /// <returns>The operating cash flow.</returns>
    public static decimal OperatingCashFlow(IEnumerable<ForecastFlow> flows)
    {
        ArgumentNullException.ThrowIfNull(flows);
        var total = flows
            .Where(flow => !flow.IsFinancing && !flow.IsCapex && !flow.IsDebtService)
            .Sum(flow => flow.IsInflow ? flow.Amount : -flow.Amount);
        return LiquidityFormat.Round2(total);
    }

    private static string DscrStatus(decimal ratio, LiquiditySettings settings) => ratio switch
    {
        _ when ratio < settings.DscrCriticalThreshold => "critical",
        _ when ratio < settings.DscrWarningThreshold => "warning",
        _ => "healthy",
    };

    private static DscrIndicatorDto Dscr(IReadOnlyList<ForecastFlow> flows, IndicatorContext context)
    {
        var end = context.Start.AddDays(context.HorizonDays);
        var inWindow = flows.Where(flow => flow.Date <= end).ToList();
        var operating = OperatingCashFlow(inWindow);
        var principal = 0m;
        var interest = 0m;
        List<DscrLineDto> lines = [];
        var grouped = new SortedDictionary<string, DscrLineDto>(StringComparer.Ordinal);
        foreach (var flow in inWindow.Where(f => !f.IsFinancing && !f.IsCapex))
        {
            if (flow.IsDebtService)
            {
                var isPrincipal = string.Equals(flow.Category, "debt_principal", StringComparison.Ordinal);
                principal += isPrincipal ? flow.Amount : 0m;
                interest += isPrincipal ? 0m : flow.Amount;
                lines.Add(new DscrLineDto { Date = ProjectionBuilder.Iso(flow.Date), Kind = isPrincipal ? "principal" : "interest", Category = flow.Category, LabelKey = flow.LabelKey, Label = flow.Label, Tier = flow.Tier, Amount = LiquidityFormat.Money(flow.Amount) });
                continue;
            }

            var kind = flow.IsInflow ? "operating_inflow" : "operating_outflow";
            var month = new DateOnly(flow.Date.Year, flow.Date.Month, 1);
            var key = string.Create(CultureInfo.InvariantCulture, $"{month:yyyy-MM}|{kind}|{flow.Category}|{flow.Tier}");
            var total = grouped.TryGetValue(key, out var line) ? decimal.Parse(line.Amount, CultureInfo.InvariantCulture) : 0m;
            grouped[key] = new DscrLineDto { Date = ProjectionBuilder.Iso(month), Kind = kind, Category = flow.Category, LabelKey = "lpApi.category." + flow.Category, Tier = flow.Tier, Amount = LiquidityFormat.Money(total + flow.Amount) };
        }

        lines.AddRange(grouped.Values);
        var service = principal + interest;
        string? value = null;
        var status = "not_applicable";
        if (service > 0m)
        {
            var ratio = operating / service;
            value = LiquidityFormat.Money(ratio);
            status = DscrStatus(ratio, context.Settings);
        }

        return new DscrIndicatorDto
        {
            Value = value,
            Status = status,
            OperatingCashFlow = LiquidityFormat.Money(operating),
            DebtService = new DebtServiceDto { Principal = LiquidityFormat.Money(principal), Interest = LiquidityFormat.Money(interest), Total = LiquidityFormat.Money(service) },
            Thresholds = new DscrThresholdsDto { Critical = LiquidityFormat.Money(context.Settings.DscrCriticalThreshold), Warning = LiquidityFormat.Money(context.Settings.DscrWarningThreshold) },
            HorizonDays = context.HorizonDays,
            Lines = [.. lines.OrderBy(l => l.Date, StringComparer.Ordinal).ThenBy(l => l.Kind, StringComparer.Ordinal)],
        };
    }

    private static string SwissCapitalStatus(decimal equity, decimal share) => equity switch
    {
        < 0m => "over_indebted",
        _ when equity < share / 2m => "half_capital_lost",
        _ when equity < share => "watch",
        _ => "ok",
    };

    private static string ItalianCapitalStatus(decimal equity, decimal share, decimal? minimum)
    {
        var loss = share - equity;
        return minimum is { } legal && equity < legal
            ? "below_legal_minimum"
            : loss switch
            {
                _ when loss > share / 2m => "half_capital_lost",
                _ when loss > share / 3m => "watch",
                _ => "ok",
            };
    }

    private static CapitalIndicatorDto Capital(LiquiditySettings settings, decimal ledgerEquity)
    {
        var equity = settings.NetEquityOverride is { } overridden ? LiquidityFormat.Round2(overridden) : ledgerEquity;
        var capital = settings.ShareCapital;
        var minimum = settings.LegalMinimumCapital;
        var swiss = string.Equals(settings.Jurisdiction, "CH", StringComparison.Ordinal);
        var source = settings.NetEquityOverride is null ? "ledger" : "override";
        var regime = swiss ? "CH_CO_725" : "IT_CC_2446_2447";
        if (capital is not > 0m)
        {
            return new CapitalIndicatorDto
            {
                Regime = regime,
                Configured = false,
                ShareCapital = LiquidityFormat.OptionalMoney(capital),
                LegalMinimum = LiquidityFormat.OptionalMoney(minimum),
                NetEquity = LiquidityFormat.Money(equity),
                Status = "ok",
                Source = source,
            };
        }

        var share = capital.Value;
        return new CapitalIndicatorDto
        {
            Regime = regime,
            Configured = true,
            ShareCapital = LiquidityFormat.Money(share),
            LegalMinimum = LiquidityFormat.OptionalMoney(minimum),
            NetEquity = LiquidityFormat.Money(equity),
            HalfCapital = LiquidityFormat.Money(share / 2m),
            CoveragePercent = LiquidityFormat.Money(equity / share * 100m),
            Status = swiss ? SwissCapitalStatus(equity, share) : ItalianCapitalStatus(equity, share, minimum),
            Source = source,
        };
    }

    private static string PfnStatus(decimal ebitda, decimal pfn, decimal debt, decimal max) => (ebitda > 0m ? pfn / ebitda : (decimal?)null) switch
    {
        { } ratio when ratio > max => "breach",
        { } ratio when ratio > max * WatchShare => "watch",
        { } => "ok",
        null when pfn > 0m => "breach",
        null when debt > 0m || ebitda != 0m => "ok",
        _ => "not_applicable",
    };

    private static PfnIndicatorDto Pfn(IndicatorContext context, decimal ebitdaDelta)
    {
        var settings = context.Settings;
        var ebitda = LiquidityFormat.Round2((settings.EbitdaOverride ?? context.Position.Ebitda) + ebitdaDelta);
        var debt = context.Position.FinancialDebt;
        var pfn = LiquidityFormat.Round2(debt - context.OpeningCash);
        return new PfnIndicatorDto
        {
            FinancialDebt = LiquidityFormat.Money(debt),
            Cash = LiquidityFormat.Money(context.OpeningCash),
            Pfn = LiquidityFormat.Money(pfn),
            Ebitda = LiquidityFormat.Money(ebitda),
            PfnEbitda = ebitda > 0m ? LiquidityFormat.Money(pfn / ebitda) : null,
            MaxRatio = LiquidityFormat.Money(settings.MaxPfnEbitda),
            Status = PfnStatus(ebitda, pfn, debt, settings.MaxPfnEbitda),
        };
    }

    private static string LiquidityStatus(bool negative, decimal lowest, decimal minimum) => negative switch
    {
        true => "negative",
        _ when lowest < minimum => "watch",
        _ => "ok",
    };

    private static LiquidityIndicatorDto Liquidity(Projection projection, LiquiditySettings settings)
    {
        var minimum = LiquidityFormat.Round2(settings.MinimumLiquidity);
        var negative = projection.Dto.NegativeBalance;
        var lowest = projection.Days.Min(day => day.Closing);
        int? runway = negative is null
            ? null
            : DateOnly.ParseExact(negative.FirstDate, "yyyy-MM-dd", CultureInfo.InvariantCulture).DayNumber - projection.Days[0].Date.DayNumber;
        return new LiquidityIndicatorDto
        {
            MinimumBalance = LiquidityFormat.Money(minimum),
            RunwayDays = runway,
            FirstNegativeDate = negative?.FirstDate,
            LowestBalance = LiquidityFormat.Money(lowest),
            Status = LiquidityStatus(negative is not null, lowest, minimum),
        };
    }
}
