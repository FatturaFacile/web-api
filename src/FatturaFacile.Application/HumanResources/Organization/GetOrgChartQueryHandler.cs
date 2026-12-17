// <copyright file="GetOrgChartQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Organization;

/// <summary>Handles <see cref="GetOrgChartQuery"/>.</summary>
/// <param name="departments">The departments.</param>
/// <param name="employees">The employees.</param>
/// <param name="teams">The teams.</param>
/// <param name="positions">The positions.</param>
public sealed class GetOrgChartQueryHandler(IRepository<Department> departments, IRepository<Employee> employees, IRepository<Team> teams, IRepository<Position> positions) : IRequestHandler<GetOrgChartQuery, IReadOnlyList<OrgChartNodeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<OrgChartNodeDto>> Handle(GetOrgChartQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<OrgChartNodeDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var active = await departments.ListAsync(x => x.IsActive, cancellationToken).ConfigureAwait(false);
        var headcount = (await employees.ListAsync(x => x.DepartmentId != null, cancellationToken).ConfigureAwait(false))
            .GroupBy(x => x.DepartmentId!.Value).ToDictionary(g => g.Key, g => g.Count());
        var teamCounts = (await teams.ListAsync(x => x.DepartmentId != null, cancellationToken).ConfigureAwait(false))
            .GroupBy(x => x.DepartmentId!.Value).ToDictionary(g => g.Key, g => g.Count());
        var positionCounts = (await positions.ListAsync(x => x.DepartmentId != null, cancellationToken).ConfigureAwait(false))
            .GroupBy(x => x.DepartmentId!.Value).ToDictionary(g => g.Key, g => g.Count());
        return
        [
            .. active
                .OrderBy(x => x.ParentId is null ? 0 : 1)
                .ThenBy(x => string.Equals(x.Code, "DEP-EXEC", StringComparison.Ordinal) ? 0 : 1)
                .ThenBy(x => x.Code, StringComparer.Ordinal)
                .Select(x => new OrgChartNodeDto(
                    x.Id,
                    x.Code,
                    x.Name,
                    x.ParentId,
                    x.ManagerEmployeeId,
                    headcount.GetValueOrDefault(x.Id),
                    teamCounts.GetValueOrDefault(x.Id),
                    positionCounts.GetValueOrDefault(x.Id))),
        ];
    }
}
