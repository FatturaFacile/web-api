// <copyright file="GetLeaveCalendarQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Handles <see cref="GetLeaveCalendarQuery"/>.</summary>
/// <param name="requests">The requests.</param>
/// <param name="employees">The employees.</param>
/// <param name="types">The leave types.</param>
public sealed class GetLeaveCalendarQueryHandler(IRepository<LeaveRequest> requests, IRepository<Employee> employees, IRepository<LeaveType> types)
    : IRequestHandler<GetLeaveCalendarQuery, IReadOnlyList<LeaveCalendarEntryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LeaveCalendarEntryDto>> Handle(GetLeaveCalendarQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<LeaveCalendarEntryDto>> HandleCoreAsync(GetLeaveCalendarQuery request, CancellationToken cancellationToken)
    {
        var from = request.From!.Value;
        var to = request.To!.Value;
        var found = await requests.ListAsync(
            x => (x.Status == LeaveRequestStatuses.Pending || x.Status == LeaveRequestStatuses.Approved) && x.StartDate <= to && x.EndDate >= from,
            cancellationToken).ConfigureAwait(false);
        Guid[] employeeIds = [.. found.Select(x => x.EmployeeId).Distinct()];
        var employeeById = (await employees.ListAsync(x => employeeIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        Guid[] typeIds = [.. found.Select(x => x.LeaveTypeId).Distinct()];
        var typeById = (await types.ListAsync(x => typeIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);

        return
        [
            .. found
                .Where(x => request.DepartmentId is null || employeeById.GetValueOrDefault(x.EmployeeId)?.DepartmentId == request.DepartmentId)
                .OrderBy(x => x.StartDate)
                .ThenBy(x => x.RequestNumber, StringComparer.Ordinal)
                .Select(x => new LeaveCalendarEntryDto
                {
                    Id = x.Id,
                    EmployeeId = x.EmployeeId,
                    EmployeeName = employeeById.GetValueOrDefault(x.EmployeeId)?.FullName,
                    DepartmentId = employeeById.GetValueOrDefault(x.EmployeeId)?.DepartmentId,
                    LeaveTypeCode = typeById.GetValueOrDefault(x.LeaveTypeId)?.Code,
                    LeaveTypeName = typeById.GetValueOrDefault(x.LeaveTypeId)?.Name,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate,
                    TotalHours = x.TotalHours,
                    Status = x.Status,
                }),
        ];
    }
}
