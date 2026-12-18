// <copyright file="RpOverloadService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>
/// Real time overload detection: a week is overloaded when the bookings (tentative ones included) exceed 100 % of the net
/// capacity. The flag and the peak load are kept on every allocation so lists and bars show them without a query.
/// </summary>
/// <param name="directory">The resource directory.</param>
/// <param name="loader">The capacity loader.</param>
/// <param name="reader">The allocation reader.</param>
/// <param name="allocations">The allocations.</param>
public sealed class RpOverloadService(
    RpResourceDirectory directory,
    RpCapacityLoader loader,
    RpAllocationReader reader,
    IRepository<RpResourceAllocation> allocations)
{
    /// <summary>The overloaded weeks of one employee between two dates.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public async Task<RpOverloadDto> ReportAsync(Guid employeeId, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var resources = await directory.ResourcesAsync([employeeId], departmentId: null, from, cancellationToken).ConfigureAwait(false);
        if (resources.Count == 0)
        {
            return RpOverloadDto.Empty;
        }

        var bookings = await reader.BookingsAsync([employeeId], from, to, cancellationToken).ConfigureAwait(false);
        var grid = await loader.GridAsync(resources, bookings, from, to, weekly: true, cancellationToken).ConfigureAwait(false);
        return Summarise(grid.GetValueOrDefault(employeeId));
    }

    /// <summary>The overloaded weeks the employee would have with an extra booking (nothing is written).</summary>
    /// <param name="resource">The resource.</param>
    /// <param name="extra">The extra booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    public Task<RpOverloadDto> SimulateAsync(RpResource resource, RpPlannedBooking extra, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(resource);
        ArgumentNullException.ThrowIfNull(extra);
        return SimulateCoreAsync(resource, extra, cancellationToken);
    }

    /// <summary>Recomputes the overload flag and the peak load of every allocation of the employees that touches the window.</summary>
    /// <param name="employeeIds">The employees.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RefreshAsync(IReadOnlyCollection<Guid> employeeIds, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employeeIds);
        return RefreshCoreAsync(employeeIds, from, to, cancellationToken);
    }

    private static RpOverloadDto Summarise(IReadOnlyDictionary<DateOnly, RpLoadCell>? cells)
    {
        var weeks = new List<RpOverloadWeekDto>();
        var peak = 0m;
        foreach (var cell in (cells ?? new Dictionary<DateOnly, RpLoadCell>()).Values.OrderBy(c => c.PeriodStart))
        {
            peak = Math.Max(peak, cell.LoadPercent);
            if (cell.IsOverloaded)
            {
                weeks.Add(new RpOverloadWeekDto(cell.PeriodStart, cell.LoadPercent));
            }
        }

        return new RpOverloadDto(weeks.Count > 0, peak, weeks);
    }

    private static decimal Peak(IReadOnlyDictionary<DateOnly, RpLoadCell>? cells, RpResourceAllocation allocation)
    {
        var peak = 0m;
        if (cells is null)
        {
            return peak;
        }

        for (var week = RpLoadGrid.WeekStart(allocation.StartDate); week <= allocation.EndDate; week = week.AddDays(7))
        {
            if (cells.TryGetValue(week, out var cell))
            {
                peak = Math.Max(peak, cell.LoadPercent);
            }
        }

        return peak;
    }

    private async Task<RpOverloadDto> SimulateCoreAsync(RpResource resource, RpPlannedBooking extra, CancellationToken cancellationToken)
    {
        var existing = await reader.BookingsAsync([resource.EmployeeId], extra.Start, extra.End, cancellationToken).ConfigureAwait(false);
        var grid = await loader.GridAsync([resource], [.. existing, extra], extra.Start, extra.End, weekly: true, cancellationToken).ConfigureAwait(false);
        return Summarise(grid.GetValueOrDefault(resource.EmployeeId));
    }

    private async Task RefreshCoreAsync(IReadOnlyCollection<Guid> employeeIds, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var distinct = employeeIds.Distinct().ToList();
        var touched = await reader.OverlappingAsync(distinct, from, to, cancellationToken).ConfigureAwait(false);
        if (touched.Count == 0)
        {
            return;
        }

        // An allocation is judged over its whole length: widen the window to the allocations that touch it.
        var start = RpLoadGrid.WeekStart(touched.Min(a => a.StartDate));
        var end = touched.Max(a => a.EndDate);
        var wide = await reader.OverlappingAsync(distinct, start, end, cancellationToken).ConfigureAwait(false);
        var resources = await directory.ResourcesAsync(distinct, departmentId: null, start, cancellationToken).ConfigureAwait(false);
        var grid = await loader.GridAsync(resources, [.. wide.Select(RpAllocationReader.ToBooking)], start, end, weekly: true, cancellationToken).ConfigureAwait(false);
        foreach (var allocation in wide)
        {
            var peak = Peak(grid.GetValueOrDefault(allocation.EmployeeId), allocation);
            var overloaded = peak > RpSaturation.RedAbove;
            if (allocation.IsOverloaded != overloaded || allocation.PeakLoadPercent != peak)
            {
                allocation.IsOverloaded = overloaded;
                allocation.PeakLoadPercent = peak;
                allocations.Update(allocation);
            }
        }
    }
}
