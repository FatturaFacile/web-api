// <copyright file="TimesheetStaff.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Reads what human resources know about the people who log time.</summary>
/// <param name="employees">The employees.</param>
/// <param name="contracts">The employment contracts.</param>
/// <param name="users">The users.</param>
public sealed class TimesheetStaff(IRepository<Employee> employees, IRepository<EmploymentContract> contracts, IUserDirectory users)
{
    /// <summary>Finds the user who manages a person.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The manager, when known.</returns>
    public async Task<Guid?> LineManagerAsync(Guid userId, CancellationToken cancellationToken)
    {
        var employee = await FindAsync(userId, cancellationToken).ConfigureAwait(false);
        if (employee?.ManagerId is not { } managerId)
        {
            return null;
        }

        var manager = await employees.ListAsync(e => e.Id == managerId, cancellationToken).ConfigureAwait(false);
        return manager.Count == 0 ? null : manager[0].UserId;
    }

    /// <summary>Finds the hourly cost of a person on a date: the loaded cost of the contract, else the employee rate.</summary>
    /// <param name="userId">The person.</param>
    /// <param name="date">The date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cost, when known.</returns>
    public async Task<decimal?> HourlyCostAsync(Guid userId, DateOnly date, CancellationToken cancellationToken)
    {
        var employee = await FindAsync(userId, cancellationToken).ConfigureAwait(false);
        if (employee is null)
        {
            return null;
        }

        var valid = await contracts
            .ListAsync(c => c.EmployeeId == employee.Id && c.StartDate <= date && (c.EndDate == null || c.EndDate >= date), cancellationToken)
            .ConfigureAwait(false);
        var loaded = valid.OrderByDescending(c => c.StartDate).FirstOrDefault()?.LoadedHourlyCost ?? 0m;
        var rate = loaded > 0m ? loaded : employee.HourlyCostRate;
        return rate > 0m ? rate : null;
    }

    /// <summary>Reads the names of people.</summary>
    /// <param name="userIds">The people.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names by user.</returns>
    public async Task<IReadOnlyDictionary<Guid, string>> NamesAsync(IEnumerable<Guid> userIds, CancellationToken cancellationToken)
    {
        var names = new Dictionary<Guid, string>();
        foreach (var userId in userIds.Distinct())
        {
            if (await users.FindAsync(userId, cancellationToken).ConfigureAwait(false) is { } user)
            {
                names[userId] = user.Name;
            }
        }

        return names;
    }

    private async Task<Employee?> FindAsync(Guid userId, CancellationToken cancellationToken)
    {
        var rows = await employees.ListAsync(e => e.UserId == userId, cancellationToken).ConfigureAwait(false);
        return rows.Count == 0 ? null : rows[0];
    }
}
