// <copyright file="TimesheetViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Timesheets;

/// <summary>Builds the views of timesheets with the names of the employees.</summary>
/// <param name="employees">The employees.</param>
/// <param name="mapper">The mapper.</param>
public sealed class TimesheetViews(IRepository<Employee> employees, IMapper mapper)
{
    /// <summary>Builds the views of timesheets.</summary>
    /// <param name="timesheets">The timesheets.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views by timesheet.</returns>
    public Task<IReadOnlyDictionary<Guid, TimesheetDto>> ViewAsync(IReadOnlyCollection<Timesheet> timesheets, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(timesheets);
        return ViewCoreAsync(timesheets, cancellationToken);
    }

    /// <summary>Builds the view of one timesheet.</summary>
    /// <param name="timesheet">The timesheet.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<TimesheetDto> ViewAsync(Timesheet timesheet, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(timesheet);
        return ViewOneAsync(timesheet, cancellationToken);
    }

    private async Task<TimesheetDto> ViewOneAsync(Timesheet timesheet, CancellationToken cancellationToken) =>
        (await ViewCoreAsync([timesheet], cancellationToken).ConfigureAwait(false))[timesheet.Id];

    private async Task<IReadOnlyDictionary<Guid, TimesheetDto>> ViewCoreAsync(IReadOnlyCollection<Timesheet> timesheets, CancellationToken cancellationToken)
    {
        var ids = timesheets.Select(x => x.EmployeeId).Distinct().ToList();
        var names = (await employees.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.FullName);
        return timesheets.ToDictionary(x => x.Id, x => mapper.Map<TimesheetDto>(x) with { EmployeeName = names.GetValueOrDefault(x.EmployeeId) });
    }
}
