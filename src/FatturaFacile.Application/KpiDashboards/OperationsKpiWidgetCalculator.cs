// <copyright file="OperationsKpiWidgetCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Operations cockpit: inventory turnover, on time in full, equipment effectiveness and scrap rate.</summary>
/// <param name="math">The ledger sums.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="operations">The production orders.</param>
public sealed class OperationsKpiWidgetCalculator(KpiLedgerMath math, KpiOrderData orders, KpiOperationsData operations) : IKpiWidgetCalculator
{
    private const int OtifTarget = 95;
    private const int OeeTarget = 75;

    private static readonly string[] CogsTypes = [LedgerAccountTypes.Cogs];
    private static readonly string[] AssetTypes = [LedgerAccountTypes.Asset];
    private static readonly string[] ExcludedOrderStatuses = [SalesOrderStatus.Draft, SalesOrderStatus.Cancelled, SalesOrderStatus.Rejected];

    /// <inheritdoc/>
    public IReadOnlyList<string> Supports { get; } = [KpiCodes.InventoryTurnover, KpiCodes.Otif, KpiCodes.Oee, KpiCodes.ScrapRate];

    /// <summary>Tells whether an order counts for on time in full: due in the period and not abandoned.</summary>
    /// <param name="order">The order.</param>
    /// <param name="filter">The filter.</param>
    /// <returns><see langword="true"/> when it counts.</returns>
    public static bool IsDue(KpiOrder order, KpiFilter filter)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(filter);
        return !ExcludedOrderStatuses.Contains(order.Status, StringComparer.Ordinal)
            && order.RequestedDeliveryDate >= filter.From
            && order.RequestedDeliveryDate <= filter.To;
    }

    /// <summary>Tells whether a production order finished in the period.</summary>
    /// <param name="order">The order.</param>
    /// <param name="filter">The filter.</param>
    /// <returns><see langword="true"/> when it did.</returns>
    public static bool IsFinishedIn(ManufacturingProductionOrder order, KpiFilter filter)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(filter);
        if (order.ActualEndDate is not { } end)
        {
            return false;
        }

        var day = DateOnly.FromDateTime(end);
        return day >= filter.From && day <= filter.To;
    }

    /// <inheritdoc/>
    public Task<decimal?> HeadlineAsync(string code, KpiFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return HeadlineAsyncCoreAsync(code, filter, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<KpiDataDictionary> PayloadAsync(string code, KpiWidgetContext context, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        return PayloadAsyncCoreAsync(code, context, cancellationToken);
    }

    private static decimal? ScrapRate(IReadOnlyCollection<ManufacturingProductionOrder> finished) =>
        KpiMath.Percent(finished.Sum(o => o.ScrappedQuantity), finished.Sum(o => o.CompletedQuantity));

    private static decimal Hours(DateTime? start, DateTime? end) =>
        start is { } a && end is { } b && b > a ? (decimal)(b - a).TotalHours : 0m;

    private static (decimal? Oee, decimal? Availability, decimal? Performance, decimal? Quality) Effectiveness(IReadOnlyCollection<ManufacturingProductionOrder> finished)
    {
        // Availability is the planned duration over the longer of planned and actual, performance the output (capped at the target) over the target, quality the good share of the output.
        var planned = 0m;
        var span = 0m;
        foreach (var order in finished)
        {
            var plannedHours = 24m * Math.Max(0, order.PlannedEndDate.DayNumber - order.PlannedStartDate.DayNumber);
            planned += plannedHours;
            span += Math.Max(plannedHours, Hours(order.ActualStartDate, order.ActualEndDate));
        }

        var target = finished.Sum(o => o.TargetQuantity);
        var output = finished.Sum(o => o.CompletedQuantity);
        if (target <= 0m || output <= 0m)
        {
            return (null, null, null, null);
        }

        var availability = span > 0m ? planned / span : 1m;
        var performance = finished.Sum(o => Math.Min(o.CompletedQuantity, o.TargetQuantity)) / target;
        var quality = (output - finished.Sum(o => o.ScrappedQuantity)) / output;
        return (
            KpiMath.Round(availability * performance * quality * 100m),
            KpiMath.Round(availability * 100m),
            KpiMath.Round(performance * 100m),
            KpiMath.Round(quality * 100m));
    }

    private static KpiDataDictionary OeePayload(IReadOnlyCollection<ManufacturingProductionOrder> finished)
    {
        var (oee, availability, performance, quality) = Effectiveness(finished);
        object[] waterfall = [];
        if (oee is { } value && availability is { } a && performance is { } p && quality is { } q)
        {
            waterfall =
            [
                KpiSteps.Step("available_time", 100m),
                KpiSteps.Step("availability_loss", KpiMath.Round(-(100m - a))),
                KpiSteps.Step("performance_loss", KpiMath.Round(-(a * (100m - p) / 100m))),
                KpiSteps.Step("quality_loss", KpiMath.Round(-(a * p / 100m * (100m - q) / 100m))),
                KpiSteps.Total("oee", value),
            ];
        }

        return new KpiDataDictionary
        {
            ["unit"] = "percent",
            ["target"] = OeeTarget,
            ["factors"] = new KpiDataDictionary { ["availability"] = availability, ["performance"] = performance, ["quality"] = quality },
            ["orders"] = finished.Count,
            ["waterfall"] = waterfall,
        };
    }

    private static KpiDataDictionary ScrapPayload(IReadOnlyCollection<ManufacturingProductionOrder> finished) => new()
    {
        ["unit"] = "percent",
        ["rate"] = ScrapRate(finished),
        ["scrapped"] = finished.Sum(o => o.ScrappedQuantity),
        ["produced"] = finished.Sum(o => o.CompletedQuantity),
        ["series"] = finished
            .GroupBy(o => KpiMath.Month(DateOnly.FromDateTime(o.ActualEndDate!.Value)), StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal)
            .Select(g => new KpiDataDictionary { ["period"] = g.Key, ["rate"] = ScrapRate([.. g]) })
            .ToList(),
    };

    private async Task<List<ManufacturingProductionOrder>> FinishedAsync(KpiFilter filter, CancellationToken cancellationToken) =>
        [.. (await operations.FinishedOrdersAsync(cancellationToken).ConfigureAwait(false)).Where(o => IsFinishedIn(o, filter))];

    private async Task<(decimal? Turnover, decimal Cogs, decimal Average)> TurnoverAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        // Cost of goods sold over the average inventory of the period, annualised.
        var cogs = await math.NetAsync(filter, CogsTypes, filter.From, filter.To, cancellationToken).ConfigureAwait(false);
        var opening = await math.NetAsync(filter, AssetTypes, from: null, filter.From.AddDays(-1), cancellationToken, ReportingClasses.Inventory).ConfigureAwait(false);
        var closing = await math.NetAsync(filter, AssetTypes, from: null, filter.To, cancellationToken, ReportingClasses.Inventory).ConfigureAwait(false);
        var average = (opening + closing) / 2m;
        return (average > 0m ? KpiMath.Round(cogs / average * (365m / filter.Days)) : null, cogs, KpiMath.Round(average));
    }

    private async Task<(decimal? Rate, int Orders, int OnTime, int Late, int Short)> OtifAsync(KpiFilter filter, CancellationToken cancellationToken)
    {
        // Due = requested delivery date, in full = everything delivered, on time = last update not after the due date.
        var due = (await orders.OrdersAsync(cancellationToken).ConfigureAwait(false)).Where(o => IsDue(o, filter)).ToList();
        var complete = due.Where(o => o.DeliveredPercentage >= 100m).ToList();
        var onTime = complete.Count(o => o.UpdatedOn <= o.RequestedDeliveryDate);
        return (KpiMath.Percent(onTime, due.Count), due.Count, onTime, complete.Count - onTime, due.Count - complete.Count);
    }

    private async Task<decimal?> HeadlineAsyncCoreAsync(string code, KpiFilter filter, CancellationToken cancellationToken) => code switch
    {
        KpiCodes.InventoryTurnover => (await TurnoverAsync(filter, cancellationToken).ConfigureAwait(false)).Turnover,
        KpiCodes.Otif => (await OtifAsync(filter, cancellationToken).ConfigureAwait(false)).Rate,
        KpiCodes.Oee => Effectiveness(await FinishedAsync(filter, cancellationToken).ConfigureAwait(false)).Oee,
        KpiCodes.ScrapRate => ScrapRate(await FinishedAsync(filter, cancellationToken).ConfigureAwait(false)),
        _ => null,
    };

    private async Task<KpiDataDictionary> PayloadAsyncCoreAsync(string code, KpiWidgetContext context, CancellationToken cancellationToken)
    {
        switch (code)
        {
            case KpiCodes.InventoryTurnover:
                var (turnover, cogs, average) = await TurnoverAsync(context.Filter, cancellationToken).ConfigureAwait(false);
                return new KpiDataDictionary { ["unit"] = "ratio", ["turnover"] = turnover, ["cogs"] = context.Money(cogs), ["average_inventory"] = context.Money(average) };
            case KpiCodes.Otif:
                var (rate, total, onTime, late, shortfall) = await OtifAsync(context.Filter, cancellationToken).ConfigureAwait(false);
                return new KpiDataDictionary
                {
                    ["unit"] = "percent",
                    ["target"] = OtifTarget,
                    ["rate"] = rate,
                    ["orders"] = total,
                    ["on_time_in_full"] = onTime,
                    ["late"] = late,
                    ["short"] = shortfall,
                };
            case KpiCodes.Oee:
                return OeePayload(await FinishedAsync(context.Filter, cancellationToken).ConfigureAwait(false));
            case KpiCodes.ScrapRate:
                return ScrapPayload(await FinishedAsync(context.Filter, cancellationToken).ConfigureAwait(false));
            default:
                return [];
        }
    }
}
