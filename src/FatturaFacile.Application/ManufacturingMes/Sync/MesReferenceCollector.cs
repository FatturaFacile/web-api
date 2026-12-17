// <copyright file="MesReferenceCollector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ManufacturingEdge;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.ManufacturingMes.Sync;

/// <summary>Reads the current machines, work orders, shifts and reason codes of the company.</summary>
/// <param name="machines">The machines.</param>
/// <param name="centers">The work centers.</param>
/// <param name="shifts">The weekly shifts.</param>
/// <param name="exceptions">The dated exceptions.</param>
/// <param name="orders">The orders.</param>
/// <param name="operations">The order operations.</param>
/// <param name="routingOperations">The routing operations.</param>
/// <param name="items">The items.</param>
/// <param name="options">The plant settings.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one read model, injected.")]
public sealed class MesReferenceCollector(
    IRepository<ManufacturingMachine> machines,
    IRepository<ManufacturingWorkCenter> centers,
    IRepository<ManufacturingWorkCenterShift> shifts,
    IRepository<ManufacturingCalendarDay> exceptions,
    IRepository<ManufacturingProductionOrder> orders,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ManufacturingOperation> routingOperations,
    IRepository<ManufacturingItem> items,
    IOptions<MesIntegrationOptions> options,
    IDateTimeProvider clock)
{
    private const string Timestamp = "yyyy-MM-dd'T'HH:mm:ss'Z'";

    /// <summary>Reads a resource.</summary>
    /// <param name="resource">The resource.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entities.</returns>
    public Task<IReadOnlyList<MesSyncSource>> CollectAsync(string resource, CancellationToken cancellationToken) => resource switch
    {
        MesSyncResources.Machines => MachinesAsync(cancellationToken),
        MesSyncResources.WorkOrders => WorkOrdersAsync(cancellationToken),
        MesSyncResources.ShiftCalendars => ShiftsAsync(cancellationToken),
        _ => Task.FromResult(ReasonCodes()),
    };

    /// <summary>Gets the first instant of today in the plant, in UTC.</summary>
    /// <returns>The instant.</returns>
    public DateTime Today()
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(options.Value.ShiftTimeZone);
        var local = TimeZoneInfo.ConvertTimeFromUtc(clock.UtcNow, zone).Date;
        return TimeZoneInfo.ConvertTimeToUtc(local, zone);
    }

    private static IReadOnlyList<MesSyncSource> ReasonCodes() =>
    [
        .. Enum.GetNames<MesSuspensionReason>().Select(name => Reason("suspension", name)),
        .. Enum.GetNames<MesDefectReason>().Select(name => Reason("defect", name)),
    ];

    private static MesSyncSource Reason(string category, string name)
    {
        var code = JsonNamingPolicy.SnakeCaseLower.ConvertName(name);
        var payload = new JsonObject
        {
            ["code"] = code,
            ["category"] = category,
            ["classification"] = null,
            ["active"] = true,
            ["labels"] = new JsonObject(),
        };
        return new MesSyncSource(StableId.From(category + "|" + code), payload.ToJsonString());
    }

    private static (decimal? Milliseconds, string Source) IdealCycle(decimal? machineSeconds, decimal runMinutes, decimal quantity)
    {
        if (machineSeconds is > 0m and var seconds)
        {
            return (seconds * 1000m, "Explicit");
        }

        return runMinutes > 0m && quantity > 0m
            ? (Math.Round(runMinutes * 60_000m / quantity, 3, MidpointRounding.AwayFromZero), "Derived")
            : (null, "Missing");
    }

    private async Task<IReadOnlyList<MesSyncSource>> MachinesAsync(CancellationToken cancellationToken)
    {
        var lines = (await centers.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.WorkCenterCode);
        var rows = await machines.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.OrderBy(m => m.MachineCode, StringComparer.Ordinal).Select(machine =>
            {
                var payload = new JsonObject
                {
                    ["machine_id"] = machine.Id.ToString("D"),
                    ["machine_code"] = machine.MachineCode,
                    ["name"] = machine.Name,
                    ["work_center_id"] = machine.WorkCenterId.ToString("D"),
                    ["asset_id"] = machine.AssetId?.ToString("D"),
                    ["power_kw"] = machine.PowerKw,
                    ["status"] = machine.Status,
                };
                if (lines.TryGetValue(machine.WorkCenterId, out var line))
                {
                    payload["line_code"] = line;
                }

                if (machine.IdealCycleTimeSecondsPerUnit is > 0m and var seconds)
                {
                    payload["ideal_cycle_ms"] = seconds * 1000m;
                }

                if (!string.IsNullOrEmpty(machine.MesProfile) && JsonNode.Parse(machine.MesProfile) is JsonObject profile)
                {
                    foreach (var (name, value) in profile)
                    {
                        if (!payload.ContainsKey(name))
                        {
                            payload[name] = value?.DeepClone();
                        }
                    }
                }

                return new MesSyncSource(machine.Id, payload.ToJsonString());
            }),
        ];
    }

    private async Task<IReadOnlyList<MesSyncSource>> WorkOrdersAsync(CancellationToken cancellationToken)
    {
        var released = (await orders.ListAsync(o => o.Status != ManufacturingProductionOrder.Planned, cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var orderIds = released.Keys.ToList();
        var rows = await operations.ListAsync(o => orderIds.Contains(o.ProductionOrderId) && !o.IsSubcontracted, cancellationToken).ConfigureAwait(false);
        var routingIds = rows.Where(o => o.OperationId != null).Select(o => o.OperationId!.Value).Distinct().ToList();
        var machineOf = (await routingOperations.ListAsync(o => routingIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id, o => o.MachineCenterId);
        var itemIds = released.Values.Select(o => o.ItemId).Distinct().ToList();
        var codes = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id, i => i.ItemCode);
        var ideal = (await machines.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(m => m.Id, m => m.IdealCycleTimeSecondsPerUnit);
        return
        [
            .. rows.OrderBy(o => released[o.ProductionOrderId].OrderNumber, StringComparer.Ordinal).ThenBy(o => o.Sequence).Select(operation =>
            {
                var order = released[operation.ProductionOrderId];
                var machineId = operation.OperationId is { } routing ? machineOf.GetValueOrDefault(routing) : null;
                var (milliseconds, source) = IdealCycle(machineId is { } id ? ideal.GetValueOrDefault(id) : null, operation.PlannedRunMinutes, order.TargetQuantity);
                var payload = new JsonObject
                {
                    ["production_order_operation_id"] = operation.Id.ToString("D"),
                    ["work_order_id"] = order.Id.ToString("D"),
                    ["order_number"] = order.OrderNumber,
                    ["operation_sequence"] = operation.Sequence,
                    ["machine_id"] = machineId?.ToString("D"),
                    ["work_center_id"] = operation.WorkCenterId.ToString("D"),
                    ["item_id"] = order.ItemId.ToString("D"),
                    ["item_sku"] = codes.GetValueOrDefault(order.ItemId),
                    ["planned_quantity"] = order.TargetQuantity,
                    ["ideal_cycle_time_ms"] = milliseconds,
                    ["ict_source"] = source,
                    ["setup_standard_ms"] = (long)Math.Round(operation.PlannedSetupMinutes * 60_000m, MidpointRounding.AwayFromZero),
                    ["scheduled_start"] = (operation.ScheduledDate ?? order.PlannedStartDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    ["scheduled_end"] = order.PlannedEndDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                    ["status"] = order.Status switch
                    {
                        ManufacturingProductionOrder.Released => "Released",
                        ManufacturingProductionOrder.InProgress => "InProgress",
                        ManufacturingProductionOrder.Cancelled => "Cancelled",
                        _ => "Completed",
                    },
                    ["erp_status_raw"] = order.Status,
                };
                return new MesSyncSource(operation.Id, payload.ToJsonString());
            }),
        ];
    }

    private async Task<IReadOnlyList<MesSyncSource>> ShiftsAsync(CancellationToken cancellationToken)
    {
        var settings = options.Value;
        var zone = TimeZoneInfo.FindSystemTimeZoneById(settings.ShiftTimeZone);
        var first = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(clock.UtcNow, zone));
        var last = first.AddDays(Math.Max(1, settings.ShiftHorizonDays) - 1);
        var active = await centers.ListAsync(c => c.Status == ManufacturingVocabulary.Active, cancellationToken).ConfigureAwait(false);
        var week = (await shifts.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToLookup(s => s.WorkCenterId);
        var dated = (await exceptions.ListAsync(e => e.CalendarDate >= first && e.CalendarDate <= last, cancellationToken).ConfigureAwait(false))
            .ToDictionary(e => (e.WorkCenterId, e.CalendarDate), e => e.AvailableHours);
        List<MesSyncSource> sources = [];
        foreach (var center in active.OrderBy(c => c.WorkCenterCode, StringComparer.Ordinal))
        {
            var days = week[center.Id].ToDictionary(s => s.Weekday, s => s.AvailableHours);
            for (var date = first; date <= last; date = date.AddDays(1))
            {
                if (!dated.TryGetValue((center.Id, date), out var hours))
                {
                    var weekday = date.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)date.DayOfWeek;
                    hours = days.Count == 0 ? center.CapacityHoursPerDay : days.GetValueOrDefault(weekday);
                }

                if (hours > 0m)
                {
                    sources.Add(Shift(center.Id, date, Math.Min(hours, 24m), zone));
                }
            }
        }

        return sources;
    }

    private MesSyncSource Shift(Guid centerId, DateOnly date, decimal hours, TimeZoneInfo zone)
    {
        var settings = options.Value;
        var starts = TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(settings.ShiftStartTime), zone);
        var ends = starts.AddSeconds((double)Math.Round(hours * 3600m, MidpointRounding.AwayFromZero));
        var holes = new JsonArray();
        foreach (var pause in settings.Breaks.Where(b => b.Minutes > 0).OrderBy(b => b.Start))
        {
            var from = TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(pause.Start), zone);
            var to = from.AddMinutes(pause.Minutes);
            if (from >= starts && to <= ends)
            {
                holes.Add((JsonNode)new JsonObject
                {
                    ["kind"] = "break",
                    ["machine_id"] = null,
                    ["from"] = from.ToString(Timestamp, CultureInfo.InvariantCulture),
                    ["to"] = to.ToString(Timestamp, CultureInfo.InvariantCulture),
                    ["reference"] = null,
                });
            }
        }

        var payload = new JsonObject
        {
            ["scope_type"] = "work_center",
            ["scope_id"] = centerId.ToString("D"),
            ["shift_code"] = "DAY",
            ["starts_at"] = starts.ToString(Timestamp, CultureInfo.InvariantCulture),
            ["ends_at"] = ends.ToString(Timestamp, CultureInfo.InvariantCulture),
            ["timezone"] = settings.ShiftTimeZone,
            ["non_production"] = holes,
        };
        return new MesSyncSource(StableId.From("shift|" + centerId.ToString("D") + "|" + date.ToString("O", CultureInfo.InvariantCulture)), payload.ToJsonString(), starts);
    }
}
