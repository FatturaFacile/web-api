// <copyright file="ListPayrollChildrenQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ListPayrollChildrenQuery"/>.</summary>
/// <param name="children">The children.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPayrollChildrenQueryHandler(IRepository<PayrollEmployeeChild> children, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPayrollChildrenQuery, GridResult<PayrollEmployeeChildDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PayrollEmployeeChildDto>> Handle(ListPayrollChildrenQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayrollEmployeeChildDto>> HandleCoreAsync(ListPayrollChildrenQuery request, CancellationToken cancellationToken)
    {
        var query = children.Query();
        if (request.EmployeeId is { } employeeId)
        {
            query = query.Where(c => c.EmployeeId == employeeId);
        }

        var ordered = query.OrderBy(c => c.DateOfBirth).ThenBy(c => c.FirstName);
        var result = await gridQuery.ExecuteAsync(ordered, PayrollListing.Children, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PayrollEmployeeChildDto>);
    }
}
