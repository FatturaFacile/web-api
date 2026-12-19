// <copyright file="SalaryDeclarations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Builds the yearly salary declaration from the payslips of the final payroll runs.</summary>
/// <param name="runs">The payroll runs.</param>
/// <param name="payslips">The payslips.</param>
/// <param name="employees">The employees.</param>
public sealed class SalaryDeclarations(IRepository<PayrollRunRecord> runs, IRepository<PayrollPayslip> payslips, PayrollEmployees employees)
{
    /// <summary>Builds the declaration of a year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="version">The version of the layout.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The declaration.</returns>
    public async Task<SalaryDeclaration> BuildAsync(int year, string version, CancellationToken cancellationToken)
    {
        var finalRuns = await runs.ListAsync(r => r.Year == year && r.Status == PayrollRunStatuses.Final, cancellationToken).ConfigureAwait(false);
        var runIds = finalRuns.Select(r => r.Id).ToList();
        var rows = await payslips.ListAsync(p => runIds.Contains(p.PayrollRunId), cancellationToken).ConfigureAwait(false);
        var known = await employees.ByIdAsync([.. rows.Select(p => p.EmployeeId).Distinct()], cancellationToken).ConfigureAwait(false);
        var lines = rows
            .Where(p => known.ContainsKey(p.EmployeeId))
            .GroupBy(p => p.EmployeeId)
            .Select(g => new SalaryDeclarationEmployee(
                g.Key,
                known[g.Key].FullName,
                known[g.Key].SwissAhvNumber,
                g.Select(p => p.Month).Distinct().Count(),
                g.Sum(p => p.GrossSalary),
                g.Sum(p => p.WithholdingTaxBasis)))
            .OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
        return new SalaryDeclaration(version, year, lines);
    }
}
