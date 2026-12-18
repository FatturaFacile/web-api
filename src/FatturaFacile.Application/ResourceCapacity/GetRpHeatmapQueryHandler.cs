// <copyright file="GetRpHeatmapQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="GetRpHeatmapQuery"/>.</summary>
/// <param name="directory">The resource directory.</param>
/// <param name="loader">The capacity loader.</param>
/// <param name="reader">The allocation reader.</param>
/// <param name="clock">The clock.</param>
public sealed class GetRpHeatmapQueryHandler(
    RpResourceDirectory directory,
    RpCapacityLoader loader,
    RpAllocationReader reader,
    TimeProvider clock) : IRequestHandler<GetRpHeatmapQuery, RpHeatmapDto>
{
    private const int DefaultWeeks = 11;

    /// <inheritdoc/>
    public Task<RpHeatmapDto> Handle(GetRpHeatmapQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RpHeatmapDto> HandleCoreAsync(GetRpHeatmapQuery request, CancellationToken cancellationToken)
    {
        var window = request.Window;
        var weekly = !string.Equals(window.Granularity, "day", StringComparison.Ordinal);
        var requestedFrom = window.FromOr(DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime));
        var requestedTo = window.ToOr(requestedFrom.AddDays(DefaultWeeks * 7));
        var from = weekly ? RpLoadGrid.WeekStart(requestedFrom) : requestedFrom;
        var to = weekly ? RpLoadGrid.WeekStart(requestedTo).AddDays(6) : requestedTo;
        var employeeIds = window.Employees();
        var resources = await directory.ResourcesAsync(employeeIds, RpFilters.Id(window.DepartmentId), from, cancellationToken).ConfigureAwait(false);
        var ids = resources.Select(r => r.EmployeeId).ToList();
        var bookings = ids.Count == 0 ? [] : await reader.BookingsAsync(ids, from, to, cancellationToken).ConfigureAwait(false);
        var grid = await loader.GridAsync(resources, bookings, from, to, weekly, cancellationToken).ConfigureAwait(false);
        var periods = new List<DateOnly>();
        for (var day = from; day <= to; day = day.AddDays(weekly ? 7 : 1))
        {
            periods.Add(day);
        }

        var rows = resources.Select(r => new RpHeatmapRowDto(
            r.EmployeeId,
            r.FullName,
            r.DepartmentId,
            r.DepartmentName,
            r.CostCenterId,
            RpSaturation.Round(r.WeeklyHours),
            [.. periods.Select(p => RpLoadCellDto.From(grid.GetValueOrDefault(r.EmployeeId)?.GetValueOrDefault(p) ?? RpLoadCell.Blank(p)))]));
        return new RpHeatmapDto(
            from,
            to,
            weekly ? "week" : "day",
            new RpThresholdsDto(RpSaturation.YellowFrom, RpSaturation.RedAbove),
            periods,
            [.. rows]);
    }
}
