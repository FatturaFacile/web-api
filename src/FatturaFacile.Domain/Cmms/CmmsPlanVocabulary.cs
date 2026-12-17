// <copyright file="CmmsPlanVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Cmms;

/// <summary>The values of the CMMS maintenance plans and spare parts, and how they map to the shared maintenance records.</summary>
public static class CmmsPlanVocabulary
{
    /// <summary>A plan due on the calendar.</summary>
    public const string TimeTrigger = "time";

    /// <summary>A plan due on the meter.</summary>
    public const string UsageTrigger = "usage";

    /// <summary>A plan due on whichever comes first.</summary>
    public const string HybridTrigger = "hybrid";

    /// <summary>The priority of a plan that names none.</summary>
    public const string DefaultPriority = "normal";

    /// <summary>The kind of a step that is done or not.</summary>
    public const string BooleanTask = "boolean";

    /// <summary>Stock that needs no action.</summary>
    public const string StockOk = "ok";

    /// <summary>Stock under its reorder thresholds.</summary>
    public const string StockLow = "low";

    /// <summary>No stock, or only the safety stock.</summary>
    public const string StockCritical = "critical";

    /// <summary>Gets the triggers.</summary>
    public static IReadOnlyList<string> Triggers { get; } = [TimeTrigger, UsageTrigger, HybridTrigger];

    /// <summary>Gets the calendar units.</summary>
    public static IReadOnlyList<string> TimeUnits { get; } = ["days", "weeks", "months", "years"];

    /// <summary>Gets the kinds of checklist steps.</summary>
    public static IReadOnlyList<string> TaskTypes { get; } = ["measurement", BooleanTask, "text"];

    /// <summary>Gets the priorities.</summary>
    public static IReadOnlyList<string> Priorities { get; } = ["low", DefaultPriority, "high", "emergency"];

    /// <summary>Gets the stock states.</summary>
    public static IReadOnlyList<string> StockStates { get; } = [StockOk, StockLow, StockCritical];

    /// <summary>Gets the trigger stored on the shared plan.</summary>
    /// <param name="trigger">The CMMS trigger.</param>
    /// <returns>The shared trigger.</returns>
    public static string ToPlanTrigger(string trigger) => trigger switch
    {
        UsageTrigger => "meter",
        HybridTrigger => "time_or_meter",
        _ => TimeTrigger,
    };

    /// <summary>Gets the CMMS trigger of a shared plan.</summary>
    /// <param name="planTrigger">The shared trigger.</param>
    /// <returns>The CMMS trigger.</returns>
    public static string ToTrigger(string planTrigger) => planTrigger switch
    {
        "meter" => UsageTrigger,
        "time_or_meter" => HybridTrigger,
        _ => TimeTrigger,
    };

    /// <summary>Gets the priority of a work order.</summary>
    /// <param name="priority">The CMMS priority.</param>
    /// <returns>The shared priority.</returns>
    public static string ToOrderPriority(string priority) => priority switch
    {
        DefaultPriority => "medium",
        "emergency" => "critical",
        _ => priority,
    };

    /// <summary>Gets the next calendar date of a cycle; months and years keep the end of month.</summary>
    /// <param name="anchor">The start of the cycle.</param>
    /// <param name="interval">The interval.</param>
    /// <param name="unit">The unit.</param>
    /// <returns>The date.</returns>
    public static DateOnly NextDate(DateOnly anchor, int interval, string unit)
    {
        var count = Math.Max(1, interval);
        return unit switch
        {
            "weeks" => anchor.AddDays(7 * count),
            "months" => anchor.AddMonths(count),
            "years" => anchor.AddYears(count),
            _ => anchor.AddDays(count),
        };
    }

    /// <summary>Gets the approximate days of a calendar interval, kept on the shared plan.</summary>
    /// <param name="interval">The interval.</param>
    /// <param name="unit">The unit.</param>
    /// <returns>The days.</returns>
    public static int IntervalDays(int interval, string unit) => Math.Max(1, interval) * unit switch
    {
        "weeks" => 7,
        "months" => 30,
        "years" => 365,
        _ => 1,
    };

    /// <summary>Classifies the stock of a spare part.</summary>
    /// <param name="onHand">The stock on hand.</param>
    /// <param name="reorderPoint">The reorder point.</param>
    /// <param name="minStock">The minimum stock.</param>
    /// <param name="safetyStock">The safety stock.</param>
    /// <returns>The state.</returns>
    public static string StockHealth(decimal onHand, decimal reorderPoint, decimal minStock, decimal safetyStock)
    {
        var empty = onHand <= 0m || (safetyStock > 0m && onHand <= safetyStock);
        var reorder = (reorderPoint > 0m && onHand <= reorderPoint) || (minStock > 0m && onHand < minStock);
        var state = reorder ? StockLow : StockOk;
        return empty ? StockCritical : state;
    }
}
