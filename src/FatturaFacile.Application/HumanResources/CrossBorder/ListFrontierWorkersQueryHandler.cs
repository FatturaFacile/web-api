// <copyright file="ListFrontierWorkersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>
/// Handles <see cref="ListFrontierWorkersQuery"/>: the profiles flagged as cross-border commuters, with the account of
/// the user and, when there is one, the employee record.
/// </summary>
/// <param name="profiles">The attendance profiles, which carry the commuter flag.</param>
/// <param name="employees">The employees.</param>
/// <param name="positions">The positions.</param>
/// <param name="departments">The departments.</param>
/// <param name="users">The user accounts.</param>
public sealed class ListFrontierWorkersQueryHandler(
    IRepository<AttEmployeeProfile> profiles,
    IRepository<Employee> employees,
    IRepository<Position> positions,
    IRepository<Department> departments,
    IUserDirectory users) : IRequestHandler<ListFrontierWorkersQuery, IReadOnlyList<FrontierWorkerDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<FrontierWorkerDto>> Handle(ListFrontierWorkersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<FrontierWorkerDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var commuters = await profiles.ListAsync(p => p.IsCrossBorderCommuter, cancellationToken).ConfigureAwait(false);
        if (commuters.Count == 0)
        {
            return [];
        }

        var userIds = commuters.Select(p => (Guid?)p.UserId).ToList();
        var records = await employees.ListAsync(e => userIds.Contains(e.UserId), cancellationToken).ConfigureAwait(false);
        var positionIds = records.Where(e => e.PositionId != null).Select(e => e.PositionId!.Value).ToList();
        var departmentIds = records.Where(e => e.DepartmentId != null).Select(e => e.DepartmentId!.Value).ToList();
        var titles = (await positions.ListAsync(p => positionIds.Contains(p.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(p => p.Id, p => p.Title);
        var names = (await departments.ListAsync(d => departmentIds.Contains(d.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(d => d.Id, d => d.Name);

        var result = new List<FrontierWorkerDto>(commuters.Count);
        foreach (var commuter in commuters)
        {
            var user = await users.FindAsync(commuter.UserId, cancellationToken).ConfigureAwait(false);
            if (user is null)
            {
                continue;
            }

            var record = records.FirstOrDefault(e => e.UserId == commuter.UserId);
            result.Add(new FrontierWorkerDto(
                commuter.Id,
                commuter.UserId,
                commuter.IsCrossBorderCommuter,
                record?.PositionId is { } position ? titles.GetValueOrDefault(position) : null,
                record?.DepartmentId is { } department ? names.GetValueOrDefault(department) : null,
                record?.HireDate,
                record?.TerminationDate,
                user.Name,
                user.Email));
        }

        return [.. result.OrderBy(w => w.Name, StringComparer.OrdinalIgnoreCase).ThenBy(w => w.UserId)];
    }
}
