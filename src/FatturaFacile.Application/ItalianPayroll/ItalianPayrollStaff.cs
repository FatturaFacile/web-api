// <copyright file="ItalianPayrollStaff.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Finds the employees a month of Italian payroll is about.</summary>
public static class ItalianPayrollStaff
{
    /// <summary>Lists the employees of the legal entity of the period (the whole company when the period has none) that were employed in the month.</summary>
    /// <param name="employees">The employees.</param>
    /// <param name="period">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The employees, ordered by employee number.</returns>
    public static Task<IReadOnlyList<Employee>> EmployedAsync(IRepository<Employee> employees, ItalianPayrollPeriod period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employees);
        ArgumentNullException.ThrowIfNull(period);
        return EmployedCoreAsync(employees, period, cancellationToken);
    }

    private static async Task<IReadOnlyList<Employee>> EmployedCoreAsync(IRepository<Employee> employees, ItalianPayrollPeriod period, CancellationToken cancellationToken)
    {
        var first = ItalianPayrollMonth.First(period);
        var last = ItalianPayrollMonth.Last(period);
        var legalEntity = period.LegalEntityId;
        var staff = await employees.ListAsync(e => e.HireDate <= last && (e.TerminationDate == null || e.TerminationDate >= first), cancellationToken).ConfigureAwait(false);
        return [.. staff.Where(e => legalEntity is null || e.LegalEntityId == legalEntity).OrderBy(e => e.EmployeeNumber, StringComparer.Ordinal)];
    }
}
