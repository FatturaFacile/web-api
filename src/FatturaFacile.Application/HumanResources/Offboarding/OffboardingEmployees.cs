// <copyright file="OffboardingEmployees.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Loads the employees shown beside the offboarding records.</summary>
/// <param name="employees">The employees.</param>
public sealed class OffboardingEmployees(IRepository<Employee> employees)
{
    /// <summary>Loads employees by identifier.</summary>
    /// <param name="ids">The identifiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The employees by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, OffboardingEmployeeDto>> ByIdAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return ByIdCoreAsync(ids, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, OffboardingEmployeeDto>> ByIdCoreAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var wanted = ids.Distinct().ToList();
        if (wanted.Count == 0)
        {
            return new Dictionary<Guid, OffboardingEmployeeDto>();
        }

        var found = await employees.ListAsync(x => wanted.Contains(x.Id), cancellationToken).ConfigureAwait(false);
        return found.ToDictionary(x => x.Id, OffboardingViews.EmployeeOf);
    }
}
