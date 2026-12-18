// <copyright file="RpCapacityLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Reads the holidays and the leave a capacity computation needs and runs it.</summary>
/// <param name="holidays">The recorded local holidays.</param>
/// <param name="leave">The leave source.</param>
public sealed class RpCapacityLoader(IRepository<RpLocalHoliday> holidays, IRpLeaveSource leave)
{
    private RpCapacityCalculator? _calculator;

    /// <summary>Gets the calculator that knows the local holidays of the tenant.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The calculator.</returns>
    public async Task<RpCapacityCalculator> CalculatorAsync(CancellationToken cancellationToken)
    {
        if (_calculator is null)
        {
            var local = await holidays.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
            _calculator = new RpCapacityCalculator(local);
        }

        return _calculator;
    }

    /// <summary>Builds the capacity grid of resources over a window.</summary>
    /// <param name="resources">The resources.</param>
    /// <param name="bookings">The bookings.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="weekly">Whether the periods are weeks, else days.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cells by employee, then by period start.</returns>
    public Task<IReadOnlyDictionary<Guid, IReadOnlyDictionary<DateOnly, RpLoadCell>>> GridAsync(
        IReadOnlyList<RpResource> resources,
        IReadOnlyList<RpPlannedBooking> bookings,
        DateOnly from,
        DateOnly to,
        bool weekly,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(resources);
        return GridCoreAsync(resources, bookings, from, to, weekly, cancellationToken);
    }

    /// <summary>The hours a booking of a number of hours per day adds over a period.</summary>
    /// <param name="resource">The resource.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="hoursPerDay">The hours per day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The hours.</returns>
    public Task<decimal> TotalHoursAsync(RpResource resource, DateOnly from, DateOnly to, decimal hoursPerDay, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(resource);
        return TotalHoursCoreAsync(resource, from, to, hoursPerDay, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, IReadOnlyDictionary<DateOnly, RpLoadCell>>> GridCoreAsync(
        IReadOnlyList<RpResource> resources,
        IReadOnlyList<RpPlannedBooking> bookings,
        DateOnly from,
        DateOnly to,
        bool weekly,
        CancellationToken cancellationToken)
    {
        var start = weekly ? RpLoadGrid.WeekStart(from) : from;
        var end = weekly ? RpLoadGrid.WeekStart(to).AddDays(6) : to;
        var calculator = await CalculatorAsync(cancellationToken).ConfigureAwait(false);
        var spans = await leave.ApprovedLeaveAsync([.. resources.Select(r => r.EmployeeId)], start, end, cancellationToken).ConfigureAwait(false);
        return RpLoadGrid.Build(calculator, resources, bookings, spans, from, to, weekly);
    }

    private async Task<decimal> TotalHoursCoreAsync(RpResource resource, DateOnly from, DateOnly to, decimal hoursPerDay, CancellationToken cancellationToken)
    {
        var calculator = await CalculatorAsync(cancellationToken).ConfigureAwait(false);
        var spans = await leave.ApprovedLeaveAsync([resource.EmployeeId], from, to, cancellationToken).ConfigureAwait(false);
        return RpLoadGrid.TotalHours(calculator, resource, from, to, hoursPerDay, spans.GetValueOrDefault(resource.EmployeeId) ?? []);
    }
}
