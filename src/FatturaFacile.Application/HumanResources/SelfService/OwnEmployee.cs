// <copyright file="OwnEmployee.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Finds the employee linked to the current user in the active company.</summary>
/// <param name="employees">The employees.</param>
/// <param name="currentUser">The current user.</param>
public sealed class OwnEmployee(IRepository<Employee> employees, ICurrentUserService currentUser)
{
    /// <summary>Loads the own record.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The employee.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">No employee is linked to the user.</exception>
    public async Task<Employee> GetAsync(CancellationToken cancellationToken)
    {
        if (currentUser.UserId is not { } userId)
        {
            throw HrErrors.NoOwnEmployee();
        }

        var found = await employees.ListAsync(x => x.UserId == userId, cancellationToken).ConfigureAwait(false);
        return found.Count > 0 ? found[0] : throw HrErrors.NoOwnEmployee();
    }
}
