// <copyright file="RpSnapshotService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>
/// Keeps the weekly capacity snapshots in step with the bookings and the calendars: one row per employee and week, with the
/// department and the cost center of the week so reports by organisational unit survive a transfer.
/// </summary>
/// <param name="directory">The resource directory.</param>
/// <param name="loader">The capacity loader.</param>
/// <param name="reader">The allocation reader.</param>
/// <param name="snapshots">The snapshots.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class RpSnapshotService(
    RpResourceDirectory directory,
    RpCapacityLoader loader,
    RpAllocationReader reader,
    IRepository<RpCapacitySnapshot> snapshots,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
{
    /// <summary>Recomputes the weekly snapshots from the Monday of the first day to the Sunday of the last day.</summary>
    /// <param name="employeeIds">The employees, or null for every employee with an active contract.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>How many weeks the window covers and how many snapshots were written.</returns>
    public async Task<RpRecalculationDto> SyncAsync(IReadOnlyCollection<Guid>? employeeIds, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var start = RpLoadGrid.WeekStart(from);
        var end = RpLoadGrid.WeekStart(to).AddDays(6);
        var resources = await directory.ResourcesAsync(employeeIds, departmentId: null, start, cancellationToken).ConfigureAwait(false);
        if (resources.Count == 0)
        {
            return new RpRecalculationDto(0, 0);
        }

        var ids = resources.Select(r => r.EmployeeId).ToList();
        var bookings = await reader.BookingsAsync(ids, start, end, cancellationToken).ConfigureAwait(false);
        var grid = await loader.GridAsync(resources, bookings, start, end, weekly: true, cancellationToken).ConfigureAwait(false);
        var existing = (await snapshots.ListAsync(s => ids.Contains(s.EmployeeId) && s.WeekStartDate >= start && s.WeekStartDate <= end, cancellationToken).ConfigureAwait(false))
            .GroupBy(s => (s.EmployeeId, s.WeekStartDate))
            .ToDictionary(g => g.Key, g => g.First());
        var now = clock.GetUtcNow().UtcDateTime;
        var written = 0;
        foreach (var resource in resources)
        {
            foreach (var (week, cell) in grid.GetValueOrDefault(resource.EmployeeId) ?? new Dictionary<DateOnly, RpLoadCell>())
            {
                var found = existing.TryGetValue((resource.EmployeeId, week), out var row);
                var snapshot = found ? row! : new RpCapacitySnapshot { EmployeeId = resource.EmployeeId, WeekStartDate = week };
                Fill(snapshot, resource, cell, now);
                if (found)
                {
                    snapshots.Update(snapshot);
                }
                else
                {
                    await snapshots.AddAsync(snapshot, cancellationToken).ConfigureAwait(false);
                }

                written++;
            }
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new RpRecalculationDto((end.DayNumber + 1 - start.DayNumber) / 7, written);
    }

    private static void Fill(RpCapacitySnapshot snapshot, RpResource resource, RpLoadCell cell, DateTime now)
    {
        snapshot.ContractualHours = RpSaturation.Round(cell.ContractualHours);
        snapshot.LeaveAndHolidayHours = RpSaturation.Round(cell.LeaveAndHolidayHours);
        snapshot.NetAvailableHours = RpSaturation.Round(cell.NetHours);
        snapshot.BillableBookedHours = RpSaturation.Round(cell.BillableHours);
        snapshot.BillableCommittedHours = RpSaturation.Round(cell.BillableCommittedHours);
        snapshot.InternalBookedHours = RpSaturation.Round(cell.InternalHours);
        snapshot.TentativeBookedHours = RpSaturation.Round(cell.SoftHours);
        snapshot.UtilizationRatePercent = cell.LoadPercent;
        snapshot.DepartmentId = resource.DepartmentId;
        snapshot.CostCenterId = resource.CostCenterId;
        snapshot.ComputedAt = now;
    }
}
