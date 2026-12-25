// <copyright file="CorridorEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>
/// The position of a profit level indicator against the interquartile range of a benchmark study, and the true-up or
/// true-down that brings the tested party back to the median. ROS, net cost plus and ROCE are percentages; the Berry ratio is
/// a ratio (1.10 is 110%). No database access.
/// </summary>
public static class CorridorEvaluator
{
    /// <summary>Return on sales.</summary>
    public const string Ros = "ROS";

    /// <summary>Net cost plus mark-up.</summary>
    public const string NetCostPlus = "NET_COST_PLUS";

    /// <summary>Berry ratio.</summary>
    public const string Berry = "BERRY_RATIO";

    /// <summary>Return on capital employed.</summary>
    public const string Roce = "ROCE";

    /// <summary>Inside the range and away from its boundaries.</summary>
    public const string Within = "WITHIN_IQR";

    /// <summary>Inside the range but close to a boundary.</summary>
    public const string Warning = "WARNING_NEAR_BOUNDARY";

    /// <summary>Under the first quartile.</summary>
    public const string Below = "OUT_OF_RANGE_BELOW_Q1";

    /// <summary>Over the third quartile.</summary>
    public const string Above = "OUT_OF_RANGE_ABOVE_Q3";

    /// <summary>No study matches.</summary>
    public const string NoBenchmark = "NO_BENCHMARK";

    /// <summary>Nothing to measure.</summary>
    public const string NoData = "NO_DATA";

    /// <summary>The default width of the warning zone, in percent of the range.</summary>
    public const decimal DefaultBufferPct = 10m;

    /// <summary>Places a value against a range.</summary>
    /// <param name="value">The value.</param>
    /// <param name="q1">The first quartile.</param>
    /// <param name="q3">The third quartile.</param>
    /// <param name="bufferPct">The width of the warning zone, in percent of the range, measured inwards.</param>
    /// <returns>The status.</returns>
    public static string Status(decimal value, decimal q1, decimal q3, decimal bufferPct)
    {
        if (value < q1)
        {
            return Below;
        }

        if (value > q3)
        {
            return Above;
        }

        var buffer = (q3 - q1) * Math.Max(0m, bufferPct) / 100m;
        return value - q1 <= buffer || q3 - value <= buffer ? Warning : Within;
    }

    /// <summary>Gets the value of an indicator.</summary>
    /// <param name="code">The indicator.</param>
    /// <param name="markup">The operating profit.</param>
    /// <param name="eligible">The eligible cost base.</param>
    /// <param name="passThrough">The costs recharged at cost.</param>
    /// <param name="capital">The invested capital.</param>
    /// <returns>The value; <see langword="null"/> when the denominator is zero.</returns>
    public static decimal? Indicator(string code, decimal markup, decimal eligible, decimal passThrough, decimal capital) => code switch
    {
        NetCostPlus => Percent(markup, eligible),
        Ros => Percent(markup, eligible + passThrough + markup),

        // Gross profit over operating expenses; the pass-through cost is the cost of sales of the service provider.
        Berry => eligible == 0m ? null : Math.Round((eligible + markup) / eligible, 4, MidpointRounding.AwayFromZero),
        _ => Percent(markup, capital),
    };

    /// <summary>Gets the profit that makes an indicator equal to a target.</summary>
    /// <param name="indicator">The indicator.</param>
    /// <param name="target">The target.</param>
    /// <param name="eligible">The eligible cost base.</param>
    /// <param name="passThrough">The costs recharged at cost.</param>
    /// <param name="capital">The invested capital.</param>
    /// <returns>The profit, to the cent.</returns>
    public static decimal MarkupForTarget(string indicator, decimal target, decimal eligible, decimal passThrough, decimal capital)
    {
        var markup = indicator switch
        {
            NetCostPlus => eligible * target / 100m,
            Ros => target >= 100m ? 0m : (eligible + passThrough) * (target / 100m) / (1m - (target / 100m)),
            Berry => (target - 1m) * eligible,
            _ => capital * target / 100m,
        };
        return Math.Round(markup, 2, MidpointRounding.AwayFromZero);
    }

    /// <summary>Names the direction of an adjustment.</summary>
    /// <param name="amount">The adjustment.</param>
    /// <returns>"TRUE_UP" for a further charge, "TRUE_DOWN" for a credit, "NONE" otherwise.</returns>
    public static string Direction(decimal amount) => amount switch
    {
        > 0m => "TRUE_UP",
        < 0m => "TRUE_DOWN",
        _ => "NONE",
    };

    private static decimal? Percent(decimal numerator, decimal denominator) =>
        denominator == 0m ? null : Math.Round(numerator / denominator * 100m, 4, MidpointRounding.AwayFromZero);
}
