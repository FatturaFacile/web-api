// <copyright file="RatioEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Computes the ratios of a jurisdiction and rates them against their thresholds.</summary>
public static class RatioEngine
{
    /// <summary>The months of the debt service coverage ratio.</summary>
    public const int HorizonMonths = 6;

    /// <summary>Computes the indicators.</summary>
    /// <param name="family">IT or CH.</param>
    /// <param name="snapshot">The figures.</param>
    /// <param name="whatIf">The simulation parameters.</param>
    /// <param name="texts">The texts of the dossier.</param>
    /// <returns>The indicators.</returns>
    public static IndicatorsDto Compute(string family, FinancialSnapshot snapshot, WhatIf whatIf, StatutoryTexts texts)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(whatIf);
        ArgumentNullException.ThrowIfNull(texts);
        var simulated = snapshot.Simulate(whatIf);
        var indicators = StatutoryReferenceData.Ratios
            .Where(r => string.Equals(r.Family, family, StringComparison.Ordinal) || string.Equals(r.Family, "ALL", StringComparison.Ordinal))
            .Select(r => Rate(r, Value(r.Code, simulated), texts))
            .ToList();
        var crisis = indicators.Where(i => i.IsCrisisIndicator).ToList();
        var level = new[] { "critical", "warning" }.FirstOrDefault(s => crisis.Exists(i => Is(i.Status, s))) ?? "ok";
        return new IndicatorsDto
        {
            Indicators = indicators,
            AlertLevel = level,
            Alerts = [.. crisis.Where(i => i.Message is not null).Select(i => new IndicatorAlertDto(i.Code, i.Status, i.Message!))],
            Dscr = new DscrDto
            {
                HorizonMonths = HorizonMonths,
                ExpectedCashFlow = SfMoney.Text(simulated["expected_cash_flow_6m"]),
                OpeningLiquidity = SfMoney.Text(simulated["opening_liquidity"]),
                DebtService = SfMoney.Text(simulated["debt_service_6m"]),
                Value = Text(Value("DSCR_6M", simulated)),
            },
            WhatIf = whatIf.Given(),
            Inputs = simulated.Values.ToDictionary(p => p.Key, p => SfMoney.Text(p.Value), StringComparer.Ordinal),
        };
    }

    /// <summary>Computes one ratio.</summary>
    /// <param name="code">The ratio.</param>
    /// <param name="s">The figures.</param>
    /// <returns>The value, or <see langword="null"/> when a denominator is zero.</returns>
    public static decimal? Value(string code, FinancialSnapshot s)
    {
        ArgumentNullException.ThrowIfNull(s);
        var ebitda = s["ebit"] + s["depreciation"];
        var netDebt = s["financial_debt"] - s["cash"];
        return code switch
        {
            "ROE" => Percent(s["net_profit"], s["equity"]),
            "ROI" => Percent(s["ebit"], s["total_assets"]),
            "ROS" => Percent(s["ebit"], s["revenue"]),
            "EBITDA" => ebitda,
            "PFN" => netDebt,
            "PFN_EBITDA" => ebitda > 0m ? Divide(netDebt, ebitda) : null,
            "CURRENT_RATIO" => Divide(s["current_assets"], s["current_liabilities"]),
            "QUICK_RATIO" => Divide(s["current_assets"] - s["inventories"], s["current_liabilities"]),
            "EQUITY_RATIO" => Percent(s["equity"], s["total_assets"]),
            "DSCR_6M" => Divide(s["expected_cash_flow_6m"] + s["opening_liquidity"], s["debt_service_6m"]),
            "NEGATIVE_EQUITY" => s["equity"],
            "FIN_CHARGES_REVENUE" => Percent(s["financial_charges"], s["revenue"]),
            "EQUITY_DEBT" => Percent(s["equity"], s["total_debt"]),
            "CASH_FLOW_ASSETS" => Percent(s["net_profit"] + s["depreciation"], s["total_assets"]),
            "LIQUIDITY_SHORT" => Percent(s["current_assets"], s["current_liabilities"]),
            "TAX_SOCIAL_DEBT_ASSETS" => Percent(s["tax_social_debt"], s["total_assets"]),
            "CAPITAL_LOSS_725" => Percent(s["equity"], s["legal_capital_base"]),
            "OVERINDEBTEDNESS_725B" => Percent(s["total_assets"], s["total_debt"]),
            _ => null,
        };
    }

    private static decimal? Divide(decimal dividend, decimal divisor) => divisor == 0m ? null : SfMoney.Round(dividend / divisor);

    private static decimal? Percent(decimal part, decimal whole) => whole == 0m ? null : SfMoney.Round(part * 100m / whole);

    private static string? Text(decimal? value) => value is { } number ? SfMoney.Text(number) : null;

    private static bool Is(string value, string wanted) => string.Equals(value, wanted, StringComparison.Ordinal);

    private static decimal? Threshold(JsonElement? value) => value switch
    {
        { ValueKind: JsonValueKind.String } element => SfMoney.Parse(element.GetString()),
        { ValueKind: JsonValueKind.Number } element => element.GetDecimal(),
        _ => null,
    };

    private static string Status(string? direction, decimal? value, decimal? warning, decimal? critical)
    {
        if (value is not { } number)
        {
            return "n/a";
        }

        if (direction is null || (warning is null && critical is null))
        {
            return "ok";
        }

        var minimum = Is(direction, "min");
        bool Beyond(decimal? threshold) => threshold is { } limit && (minimum ? number < limit : number > limit);
        var mild = Beyond(warning) ? "warning" : "ok";
        return Beyond(critical) ? "critical" : mild;
    }

    private static IndicatorDto Rate(RatioReference ratio, decimal? value, StatutoryTexts texts)
    {
        var warning = Threshold(ratio.WarningThreshold);
        var critical = Threshold(ratio.CriticalThreshold);
        var status = Status(ratio.Direction, value, warning, critical);
        var label = texts.Find($"ratio.{ratio.Code}.label") ?? ratio.Code;
        string? message = null;
        if (Is(status, "warning") || Is(status, "critical"))
        {
            var parameters = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["label"] = label,
                ["value"] = Text(value)!,
                ["threshold"] = Text(Is(status, "critical") ? critical : warning) ?? "-",
            };
            message = texts.Render("alert." + status, parameters).Body;
        }

        return new IndicatorDto
        {
            Code = ratio.Code,
            Label = label,
            Description = texts.Find($"ratio.{ratio.Code}.description") ?? string.Empty,
            Unit = ratio.Unit,
            Value = Text(value),
            Status = status,
            Direction = ratio.Direction,
            WarningThreshold = Text(warning),
            CriticalThreshold = Text(critical),
            IsCrisisIndicator = ratio.IsCrisisIndicator,
            Message = message,
        };
    }
}
