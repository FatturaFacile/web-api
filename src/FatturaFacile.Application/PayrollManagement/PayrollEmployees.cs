// <copyright file="PayrollEmployees.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Finds the employees of the company for the payroll module.</summary>
/// <param name="employees">The employees.</param>
public sealed class PayrollEmployees(IRepository<Employee> employees)
{
    /// <summary>Gets an employee of the company; the tenant filter answers "not found" for the employees of other companies.</summary>
    /// <param name="id">The identifier of the employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The employee.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The employee does not exist.</exception>
    public async Task<Employee> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        (await employees.ListAsync(e => e.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw PayrollErrors.EmployeeNotFound();

    /// <summary>Lists the employees of a set of identifiers.</summary>
    /// <param name="ids">The employees.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The employees by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, Employee>> ByIdAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return ByIdCoreAsync(ids, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, Employee>> ByIdCoreAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var rows = await employees.ListAsync(e => ids.Contains(e.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(e => e.Id);
    }
}
