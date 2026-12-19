// <copyright file="ListRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="ListRequestsQuery"/>.</summary>
/// <param name="requests">The leave requests.</param>
/// <param name="employees">The employees.</param>
/// <param name="views">The request views.</param>
/// <param name="actors">The actors.</param>
/// <param name="gridQuery">The grid query.</param>
public sealed class ListRequestsQueryHandler(IRepository<LmLeaveRequest> requests, IRepository<Employee> employees, LmRequestViews views, LmActors actors, IGridQuery gridQuery)
    : IRequestHandler<ListRequestsQuery, GridResult<LmRequestDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<LmRequestDto>> Handle(ListRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<LmLeaveRequest> Narrow(IQueryable<LmLeaveRequest> query, ListRequestsQuery request)
    {
        if (!string.IsNullOrEmpty(request.Country))
        {
            var country = request.Country.ToUpperInvariant();
            query = query.Where(x => x.Country == country);
        }

        if (!string.IsNullOrEmpty(request.LeaveType))
        {
            var leaveType = request.LeaveType;
            query = query.Where(x => x.LeaveType == leaveType);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(x => x.Status == status);
        }

        if (!string.IsNullOrEmpty(request.DepartmentId))
        {
            var wanted = Guid.TryParse(request.DepartmentId, out var departmentId) ? departmentId : Guid.Empty;
            query = query.Where(x => x.DepartmentId == wanted);
        }

        if (LmDates.TryParse(request.From, out var from))
        {
            query = query.Where(x => x.EndDate >= from);
        }

        if (LmDates.TryParse(request.To, out var to))
        {
            query = query.Where(x => x.StartDate <= to);
        }

        return query;
    }

    private async Task<GridResult<LmRequestDto>> HandleCoreAsync(ListRequestsQuery request, CancellationToken cancellationToken)
    {
        var query = Narrow(requests.Query(), request);
        if (await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false))
        {
            if (!string.IsNullOrEmpty(request.EmployeeId))
            {
                var wanted = Guid.TryParse(request.EmployeeId, out var employeeId) ? employeeId : Guid.Empty;
                query = query.Where(x => x.EmployeeId == wanted);
            }
        }
        else
        {
            var me = actors.RequireUserId();
            Guid[] own = [.. (await employees.ListAsync(x => x.UserId == me, cancellationToken).ConfigureAwait(false)).Select(x => x.Id)];
            query = query.Where(x => own.Contains(x.EmployeeId));
        }

        var ordered = query.OrderByDescending(x => x.StartDate).ThenByDescending(x => x.CreatedAt).ThenBy(x => x.Id);
        var result = await gridQuery.ExecuteAsync(ordered, LmListing.Requests, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var page = result.Page?.Items ?? [];
        var shown = await views.ViewManyAsync([.. page], cancellationToken).ConfigureAwait(false);
        var byId = shown.ToDictionary(x => x.Id);
        return result.Map(x => byId[x.Id]);
    }
}
