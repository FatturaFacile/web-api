// <copyright file="GetRpUtilizationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>
/// Handles <see cref="GetRpUtilizationQuery"/>. The weekly snapshots of the window are brought up to date first, then summed by
/// resource, department or cost center. Actual counts committed billable bookings, forecast adds the tentative ones.
/// </summary>
/// <param name="directory">The resource directory.</param>
/// <param name="snapshotService">The snapshot service.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="targets">The utilization targets.</param>
/// <param name="clock">The clock.</param>
public sealed class GetRpUtilizationQueryHandler(
    RpResourceDirectory directory,
    RpSnapshotService snapshotService,
    IRepository<RpCapacitySnapshot> snapshots,
    IRepository<RpUtilizationTarget> targets,
    TimeProvider clock) : IRequestHandler<GetRpUtilizationQuery, RpUtilizationReportDto>
{
    private const decimal DefaultTarget = 75m;

    private const decimal Tolerance = 5m;

    /// <inheritdoc/>
    public Task<RpUtilizationReportDto> Handle(GetRpUtilizationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal? ScopeTarget(IReadOnlyList<RpUtilizationTarget> all, Guid? departmentId, Guid? costCenterId) =>
        all.FirstOrDefault(t => t.DepartmentId == departmentId && t.CostCenterId == costCenterId)?.TargetPercent;

    private static string Status(decimal gap) => gap switch
    {
        _ when Math.Abs(gap) <= Tolerance => "on_target",
        < 0m => "below_target",
        _ => "above_target",
    };

    private static RpUtilizationLineDto Line(Guid? id, string name, Sums sums, decimal target)
    {
        var actual = sums.Net > 0m ? RpSaturation.Round(sums.Committed / sums.Net * 100m) : 0m;
        var forecast = sums.Net > 0m ? RpSaturation.Round(sums.Billable / sums.Net * 100m) : 0m;
        var gap = RpSaturation.Round(actual - target);
        return new RpUtilizationLineDto
        {
            KeyId = id,
            KeyName = name,
            NetAvailableHours = RpSaturation.Round(sums.Net),
            BillableCommittedHours = RpSaturation.Round(sums.Committed),
            BillableBookedHours = RpSaturation.Round(sums.Billable),
            InternalBookedHours = RpSaturation.Round(sums.Internal),
            TentativeBookedHours = RpSaturation.Round(sums.Tentative),
            ActualBillablePercent = actual,
            ForecastBillablePercent = forecast,
            TargetPercent = RpSaturation.Round(target),
            GapPercent = gap,
            Status = Status(gap),
        };
    }

    private static (string Key, Guid? Id, string Name, decimal Target) Locate(
        string groupBy,
        RpCapacitySnapshot row,
        Dictionary<Guid, RpResource> profiles,
        IReadOnlyList<RpUtilizationTarget> all,
        decimal fallback)
    {
        var departmentTarget = ScopeTarget(all, row.DepartmentId, costCenterId: null);
        var costCenterTarget = ScopeTarget(all, departmentId: null, row.CostCenterId);
        return groupBy switch
        {
            "department" => (row.DepartmentId?.ToString() ?? string.Empty, row.DepartmentId, DepartmentName(profiles, row.DepartmentId), departmentTarget ?? fallback),
            "cost_center" => (row.CostCenterId?.ToString() ?? string.Empty, row.CostCenterId, CostCenterName(profiles, row.CostCenterId), costCenterTarget ?? fallback),
            _ => (row.EmployeeId.ToString(), row.EmployeeId, profiles.TryGetValue(row.EmployeeId, out var profile) ? profile.FullName : row.EmployeeId.ToString(), departmentTarget ?? costCenterTarget ?? fallback),
        };
    }

    private static string DepartmentName(Dictionary<Guid, RpResource> profiles, Guid? id) =>
        id is not { } value ? "unassigned" : profiles.Values.FirstOrDefault(p => p.DepartmentId == value)?.DepartmentName ?? value.ToString();

    private static string CostCenterName(Dictionary<Guid, RpResource> profiles, Guid? id) =>
        id is not { } value ? "unassigned" : profiles.Values.FirstOrDefault(p => p.CostCenterId == value)?.CostCenterName ?? value.ToString();

    private async Task<RpUtilizationReportDto> HandleCoreAsync(GetRpUtilizationQuery request, CancellationToken cancellationToken)
    {
        var window = request.Window;
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var requestedFrom = window.FromOr(new DateOnly(today.Year, today.Month, 1));
        var requestedTo = window.ToOr(new DateOnly(requestedFrom.Year, requestedFrom.Month, DateTime.DaysInMonth(requestedFrom.Year, requestedFrom.Month)));
        var groupBy = string.IsNullOrEmpty(window.GroupBy) ? "resource" : window.GroupBy;
        var start = RpLoadGrid.WeekStart(requestedFrom);
        var end = RpLoadGrid.WeekStart(requestedTo);
        _ = await snapshotService.SyncAsync(employeeIds: null, start, end, cancellationToken).ConfigureAwait(false);
        var rows = await snapshots.ListAsync(s => s.WeekStartDate >= start && s.WeekStartDate <= end, cancellationToken).ConfigureAwait(false);
        var profiles = (await directory.ResourcesAsync(departmentId: null, start, cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.EmployeeId);
        var all = await targets.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var tenantTarget = ScopeTarget(all, departmentId: null, costCenterId: null);
        var fallback = tenantTarget ?? DefaultTarget;
        var groups = new Dictionary<string, Group>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var (key, id, name, target) = Locate(groupBy, row, profiles, all, fallback);
            if (!groups.TryGetValue(key, out var group))
            {
                group = new Group(id, name, target);
                groups[key] = group;
            }

            group.Sums.Net += row.NetAvailableHours;
            group.Sums.Committed += row.BillableCommittedHours;
            group.Sums.Billable += row.BillableBookedHours;
            group.Sums.Internal += row.InternalBookedHours;
            group.Sums.Tentative += row.TentativeBookedHours;
        }

        var lines = groups.Values.Select(g => Line(g.Id, g.Name, g.Sums, g.Target)).OrderBy(l => l.KeyName, StringComparer.Ordinal).ToList();
        var totals = new Sums();
        foreach (var group in groups.Values)
        {
            totals.Net += group.Sums.Net;
            totals.Committed += group.Sums.Committed;
            totals.Billable += group.Sums.Billable;
            totals.Internal += group.Sums.Internal;
            totals.Tentative += group.Sums.Tentative;
        }

        return new RpUtilizationReportDto(start, end.AddDays(6), groupBy, RpSaturation.Round(fallback), lines, Line(id: null, "total", totals, fallback));
    }

    private sealed class Sums
    {
        public decimal Net { get; set; }

        public decimal Committed { get; set; }

        public decimal Billable { get; set; }

        public decimal Internal { get; set; }

        public decimal Tentative { get; set; }
    }

    private sealed class Group(Guid? id, string name, decimal target)
    {
        public Guid? Id { get; } = id;

        public string Name { get; } = name;

        public decimal Target { get; } = target;

        public Sums Sums { get; } = new();
    }
}
