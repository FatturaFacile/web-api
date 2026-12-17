// <copyright file="ListEmployeesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>Handles <see cref="ListEmployeesQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="audit">The audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListEmployeesQueryHandler(IRepository<Employee> employees, IGridQuery gridQuery, HrAudit audit, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<ListEmployeesQuery, GridResult<EmployeeDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<EmployeeDto>> Handle(ListEmployeesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<EmployeeDto>> HandleCoreAsync(ListEmployeesQuery request, CancellationToken cancellationToken)
    {
        var query = employees.Query();
        if (request.EmploymentStatus is { } status)
        {
            query = query.Where(x => x.EmploymentStatus == status);
        }

        if (request.DepartmentId is { } department)
        {
            query = query.Where(x => x.DepartmentId == department);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(x => x.CreatedAt), EmployeeListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        await audit.ReadAsync("*", "listed", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<EmployeeDto>);
    }
}
