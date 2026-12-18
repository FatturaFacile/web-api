// <copyright file="AttendanceDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.HumanResources.SelfService;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Attendance;

/// <summary>Finds the employee a request is about and decides who may reach the time of whom.</summary>
/// <param name="own">The employee of the caller.</param>
/// <param name="actors">The caller.</param>
/// <param name="employees">The employees.</param>
public sealed class AttendanceDirectory(OwnEmployee own, TimeActors actors, IRepository<Employee> employees)
{
    /// <summary>Builds the summary of an employee.</summary>
    /// <param name="employee">The employee.</param>
    /// <returns>The summary.</returns>
    public static AttEmployeeDto Summary(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);
        return new AttEmployeeDto { Id = employee.Id, EmployeeNumber = employee.EmployeeNumber, FullName = employee.FullName, DepartmentId = employee.DepartmentId };
    }

    /// <summary>Resolves the person a request is about: the caller, or somebody else for the personnel office.</summary>
    /// <param name="requested">The person asked for, null for the caller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The person (the user of the employee).</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The records belong to somebody else.</exception>
    public async Task<Guid> ResolveAsync(Guid? requested, CancellationToken cancellationToken)
    {
        var me = actors.RequireUserId();
        var userId = requested ?? me;
        await actors.EnsureCanReachAsync(userId, cancellationToken).ConfigureAwait(false);
        return userId;
    }

    /// <summary>Loads the employee of a person.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The employee.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The person has no employee record.</exception>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The caller has no employee record.</exception>
    public async Task<Employee> EmployeeAsync(Guid userId, CancellationToken cancellationToken)
    {
        return userId == actors.RequireUserId()
            ? await own.GetAsync(cancellationToken).ConfigureAwait(false)
            : (await employees.ListAsync(e => e.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? throw HrErrors.EmployeeNotFound();
    }

    /// <summary>Loads the summary of the employee of a person.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    public async Task<AttEmployeeDto> SummaryAsync(Guid userId, CancellationToken cancellationToken) =>
        Summary(await EmployeeAsync(userId, cancellationToken).ConfigureAwait(false));

    /// <summary>Loads the summaries of the employees of some people.</summary>
    /// <param name="userIds">The people.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summaries by person; a person without an employee record is missing.</returns>
    public Task<IReadOnlyDictionary<Guid, AttEmployeeDto>> SummariesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(userIds);
        return LoadSummariesAsync(userIds, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, AttEmployeeDto>> LoadSummariesAsync(IReadOnlyCollection<Guid> userIds, CancellationToken cancellationToken)
    {
        if (userIds.Count == 0)
        {
            return new Dictionary<Guid, AttEmployeeDto>();
        }

        var ids = userIds.Cast<Guid?>().ToList();
        var found = await employees.ListAsync(e => ids.Contains(e.UserId), cancellationToken).ConfigureAwait(false);
        return found.Where(e => e.UserId is not null).GroupBy(e => e.UserId!.Value).ToDictionary(g => g.Key, g => Summary(g.First()));
    }
}
