// <copyright file="RosterActors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>Who the caller is in shift planning: the managers are told apart by the module access, the employees by their employee record.</summary>
/// <param name="currentUser">The current user.</param>
/// <param name="employees">The employees.</param>
public sealed class RosterActors(ICurrentUserService currentUser, IRepository<HrEmployeeRecord> employees)
{
    private Guid? _employeeId;

    /// <summary>Gets the current user.</summary>
    /// <returns>The identifier of the user.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">Nobody is signed in.</exception>
    public Guid RequireUserId() => currentUser.UserId ?? throw RosterErrors.NoEmployee();

    /// <summary>Gets the employee record linked to the current user.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the employee.</returns>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">No employee record is linked to the user.</exception>
    public async Task<Guid> RequireEmployeeIdAsync(CancellationToken cancellationToken)
    {
        if (_employeeId is { } known)
        {
            return known;
        }

        var userId = RequireUserId();
        var mine = await employees.ListAsync(x => x.UserId == userId, cancellationToken).ConfigureAwait(false);
        _employeeId = mine.OrderBy(x => x.Id).Select(x => (Guid?)x.Id).FirstOrDefault() ?? throw RosterErrors.NoEmployee();
        return _employeeId.Value;
    }
}
