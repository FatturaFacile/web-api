// <copyright file="PayrollMonthBases.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Loads what the calculation of the payslips of a month starts from.</summary>
/// <param name="employees">The employees.</param>
/// <param name="profiles">The payroll profiles.</param>
/// <param name="inputs">The variable inputs.</param>
/// <param name="settings">The Swiss payroll settings.</param>
public sealed class PayrollMonthBases(IRepository<Employee> employees, IRepository<PayrollEmployeeProfile> profiles, IRepository<PayrollTimeInput> inputs, IRepository<PayrollSwissSettings> settings)
{
    /// <summary>Loads the employees employed in a month with their profile and inputs.</summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="month">The month (1-12).</param>
    /// <param name="employeeId">Narrows the list to an employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the calculation starts from, by employee name.</returns>
    public async Task<IReadOnlyList<PayrollMonthBasis>> LoadAsync(int year, int month, Guid? employeeId, CancellationToken cancellationToken)
    {
        var first = new DateOnly(year, month, 1);
        var last = first.AddMonths(1).AddDays(-1);
        var people = (await employees.ListAsync(e => employeeId == null || e.Id == employeeId, cancellationToken).ConfigureAwait(false))
            .Where(e => e.HireDate <= last && (e.TerminationDate == null || e.TerminationDate >= first))
            .OrderBy(e => e.FullName, StringComparer.OrdinalIgnoreCase)
            .ThenBy(e => e.Id)
            .ToList();
        var ids = people.ConvertAll(e => e.Id);
        var stored = (await profiles.ListAsync(p => ids.Contains(p.EmployeeId), cancellationToken).ConfigureAwait(false))
            .DistinctBy(p => p.EmployeeId)
            .ToDictionary(p => p.EmployeeId);
        var monthly = (await inputs.ListAsync(i => i.Year == year && i.Month == month && ids.Contains(i.EmployeeId), cancellationToken).ConfigureAwait(false)).ToLookup(i => i.EmployeeId);
        var saved = (await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return [.. people.Select(e => new PayrollMonthBasis(e, stored.GetValueOrDefault(e.Id), [.. monthly[e.Id]], saved))];
    }
}
