// <copyright file="ListEmployeeProfilesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ListEmployeeProfilesQuery"/>.</summary>
/// <param name="profiles">The payroll profiles.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListEmployeeProfilesQueryHandler(IRepository<PayrollEmployeeProfile> profiles, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListEmployeeProfilesQuery, GridResult<PayrollEmployeeProfileDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PayrollEmployeeProfileDto>> Handle(ListEmployeeProfilesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayrollEmployeeProfileDto>> HandleCoreAsync(ListEmployeeProfilesQuery request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId;
        var ordered = profiles.Query().Where(p => employeeId == null || p.EmployeeId == employeeId).OrderBy(p => p.CreatedAt).ThenBy(p => p.Id);
        var result = await gridQuery.ExecuteAsync(ordered, PayrollListing.EmployeeProfiles, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<PayrollEmployeeProfileDto>);
    }
}
