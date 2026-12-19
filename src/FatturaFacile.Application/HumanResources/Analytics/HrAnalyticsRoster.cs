// <copyright file="HrAnalyticsRoster.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>Loads the people and the departments the workforce analytics count.</summary>
/// <param name="employees">The employees.</param>
/// <param name="departments">The departments.</param>
public sealed class HrAnalyticsRoster(IRepository<Employee> employees, IRepository<Department> departments)
{
    private const string Candidate = "candidate";

    /// <summary>Loads the employees, without the candidates.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The employees.</returns>
    public Task<IReadOnlyList<Employee>> EmployeesAsync(CancellationToken cancellationToken) =>
        employees.ListAsync(x => x.EmploymentStatus != Candidate, cancellationToken);

    /// <summary>Loads the names of the departments.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names by department.</returns>
    public async Task<IReadOnlyDictionary<Guid, string>> DepartmentNamesAsync(CancellationToken cancellationToken)
    {
        var found = await departments.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return found.ToDictionary(x => x.Id, x => x.Name);
    }
}
