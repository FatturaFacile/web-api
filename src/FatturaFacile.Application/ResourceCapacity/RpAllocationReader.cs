// <copyright file="RpAllocationReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Reads the allocations of the tenant that overlap a window.</summary>
/// <param name="allocations">The allocations.</param>
public sealed class RpAllocationReader(IRepository<RpResourceAllocation> allocations)
{
    /// <summary>Reads a booking as the load engine sees it.</summary>
    /// <param name="allocation">The allocation.</param>
    /// <returns>The booking.</returns>
    public static RpPlannedBooking ToBooking(RpResourceAllocation allocation)
    {
        ArgumentNullException.ThrowIfNull(allocation);
        return new RpPlannedBooking(
            allocation.EmployeeId,
            allocation.StartDate,
            allocation.EndDate,
            allocation.AllocatedHoursPerDay,
            RpBookingTypes.IsCommitted(allocation.BookingType),
            allocation.IsBillable);
    }

    /// <summary>The allocations that overlap the window.</summary>
    /// <param name="employeeIds">The employees, or null for all.</param>
    /// <param name="from">The first day of the window.</param>
    /// <param name="to">The last day of the window.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The allocations.</returns>
    public Task<IReadOnlyList<RpResourceAllocation>> OverlappingAsync(IReadOnlyCollection<Guid>? employeeIds, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var restricted = employeeIds?.ToList();
        return allocations.ListAsync(
            a => (restricted == null || restricted.Contains(a.EmployeeId)) && a.StartDate <= to && a.EndDate >= from,
            cancellationToken);
    }

    /// <summary>The bookings that overlap the window.</summary>
    /// <param name="employeeIds">The employees, or null for all.</param>
    /// <param name="from">The first day of the window.</param>
    /// <param name="to">The last day of the window.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bookings.</returns>
    public async Task<IReadOnlyList<RpPlannedBooking>> BookingsAsync(IReadOnlyCollection<Guid>? employeeIds, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var found = await OverlappingAsync(employeeIds, from, to, cancellationToken).ConfigureAwait(false);
        return [.. found.Select(ToBooking)];
    }
}
