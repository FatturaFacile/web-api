// <copyright file="ListPayrollAbsencesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ListPayrollAbsencesQuery"/>.</summary>
/// <param name="absences">The absences.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPayrollAbsencesQueryHandler(IRepository<PayrollAbsence> absences, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPayrollAbsencesQuery, GridResult<PayrollAbsenceDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PayrollAbsenceDto>> Handle(ListPayrollAbsencesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayrollAbsenceDto>> HandleCoreAsync(ListPayrollAbsencesQuery request, CancellationToken cancellationToken)
    {
        var query = absences.Query();
        if (request.EmployeeId is { } employeeId)
        {
            query = query.Where(a => a.EmployeeId == employeeId);
        }

        if (request.Year is { } year)
        {
            var first = new DateOnly(year, request.Month ?? 1, 1);
            var last = request.Month is null ? new DateOnly(year, 12, 31) : first.AddMonths(1).AddDays(-1);
            query = query.Where(a => a.StartDate <= last && a.EndDate >= first);
        }

        var ordered = query.OrderByDescending(a => a.StartDate).ThenBy(a => a.EmployeeId);
        var result = await gridQuery.ExecuteAsync(ordered, PayrollListing.Absences, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PayrollAbsenceDto>);
    }
}
