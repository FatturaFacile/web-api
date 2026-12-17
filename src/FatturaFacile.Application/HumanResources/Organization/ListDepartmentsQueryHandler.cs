// <copyright file="ListDepartmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Handles <see cref="ListDepartmentsQuery"/>.</summary>
/// <param name="departments">The departments.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListDepartmentsQueryHandler(IRepository<Department> departments, IGridQuery gridQuery, IMapper mapper) : IRequestHandler<ListDepartmentsQuery, GridResult<DepartmentDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DepartmentDto>> Handle(ListDepartmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<DepartmentDto>> HandleCoreAsync(ListDepartmentsQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(departments.Query().OrderBy(x => x.Code), OrganizationListing.Departments, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<DepartmentDto>);
    }
}
