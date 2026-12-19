// <copyright file="RosterEmployeeDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Reads the contracts and the positions of the employees for the roster. The position of an employee counts as a skill.</summary>
/// <param name="employees">The employees.</param>
/// <param name="contracts">The employment contracts.</param>
public sealed class RosterEmployeeDirectory(IRepository<HrEmployeeRecord> employees, IRepository<EmploymentContract> contracts)
{
    /// <summary>Reads the profiles of the employees that have an active contract on a day.</summary>
    /// <param name="employeeIds">The employees.</param>
    /// <param name="day">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profiles by employee; employees without an active contract are missing.</returns>
    public Task<IReadOnlyDictionary<Guid, RosterEmployeeProfile>> ProfilesForAsync(IReadOnlyCollection<Guid> employeeIds, DateOnly day, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employeeIds);
        return ProfilesCoreAsync(employeeIds, day, cancellationToken);
    }

    /// <summary>Lists the employees with an active contract on a day who hold a skill.</summary>
    /// <param name="skillId">The required skill, or null for every employee.</param>
    /// <param name="day">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The employees.</returns>
    public async Task<IReadOnlyList<Guid>> EmployeesWithSkillAsync(Guid? skillId, DateOnly day, CancellationToken cancellationToken)
    {
        var active = (await contracts.ListAsync(ActiveOn(day), cancellationToken).ConfigureAwait(false))
            .Select(x => x.EmployeeId)
            .Distinct()
            .ToList();
        if (skillId is not { } skill)
        {
            return active;
        }

        var holders = (await employees.ListAsync(x => x.PositionId == skill, cancellationToken).ConfigureAwait(false)).Select(x => x.Id).ToHashSet();
        return [.. active.Where(holders.Contains)];
    }

    /// <summary>Reads the full names of employees.</summary>
    /// <param name="employeeIds">The employees.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names by employee.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> NamesAsync(IReadOnlyCollection<Guid> employeeIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employeeIds);
        return NamesCoreAsync(employeeIds, cancellationToken);
    }

    private static Expression<Func<EmploymentContract, bool>> ActiveOn(DateOnly day) =>
        x => x.IsActive && x.StartDate <= day && (x.EndDate == null || x.EndDate >= day);

    private static decimal Cost(EmploymentContract contract, HrEmployeeRecord person)
    {
        var fallback = contract.HourlyRate > 0 ? contract.HourlyRate : person.HourlyCostRate;
        return contract.LoadedHourlyCost > 0 ? contract.LoadedHourlyCost : fallback;
    }

    private static bool RegularNightWork(string? terms)
    {
        if (string.IsNullOrWhiteSpace(terms))
        {
            return false;
        }

        try
        {
            using var document = JsonDocument.Parse(terms);
            return document.RootElement.ValueKind == JsonValueKind.Object
                && document.RootElement.TryGetProperty("regular_night_work", out var flag)
                && flag.ValueKind == JsonValueKind.True;
        }
        catch (JsonException)
        {
            return false;
        }
    }

    private async Task<IReadOnlyDictionary<Guid, RosterEmployeeProfile>> ProfilesCoreAsync(IReadOnlyCollection<Guid> employeeIds, DateOnly day, CancellationToken cancellationToken)
    {
        var profiles = new Dictionary<Guid, RosterEmployeeProfile>();
        if (employeeIds.Count == 0)
        {
            return profiles;
        }

        var ids = employeeIds.Distinct().ToList();
        var people = (await employees.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var isActive = ActiveOn(day).Compile();
        var active = (await contracts.ListAsync(x => ids.Contains(x.EmployeeId), cancellationToken).ConfigureAwait(false)).Where(isActive);
        foreach (var contract in active.OrderBy(c => c.StartDate).ThenBy(c => c.Id))
        {
            if (people.TryGetValue(contract.EmployeeId, out var person))
            {
                Guid[] skills = person.PositionId is { } position ? [position] : [];
                profiles[contract.EmployeeId] = new RosterEmployeeProfile(contract.EmployeeId, person.FullName, contract.WeeklyHours, Cost(contract, person), skills, RegularNightWork(contract.Terms));
            }
        }

        return profiles;
    }

    private async Task<IReadOnlyDictionary<Guid, string>> NamesCoreAsync(IReadOnlyCollection<Guid> employeeIds, CancellationToken cancellationToken)
    {
        var ids = employeeIds.Distinct().ToList();
        return (await employees.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id, x => x.FullName);
    }
}
