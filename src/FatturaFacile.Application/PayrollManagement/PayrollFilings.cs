// <copyright file="PayrollFilings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Adds up the payslips of the final payroll runs by employee for the declarations to the authorities.</summary>
/// <param name="runs">The payroll runs.</param>
/// <param name="payslips">The payslips.</param>
/// <param name="lines">The payslip lines.</param>
/// <param name="profiles">The payroll profiles.</param>
/// <param name="employees">The employees.</param>
public sealed class PayrollFilings(
    IRepository<PayrollRunRecord> runs,
    IRepository<PayrollPayslip> payslips,
    IRepository<PayrollPayslipLine> lines,
    IRepository<PayrollEmployeeProfile> profiles,
    PayrollEmployees employees)
{
    /// <summary>Totals the employees of a declaration.</summary>
    /// <param name="kind">The kind of declaration.</param>
    /// <param name="year">The year.</param>
    /// <param name="month">The month, none for an annual declaration.</param>
    /// <param name="version">The version of the layout.</param>
    /// <param name="employeeRows">The employees.</param>
    /// <returns>The declaration.</returns>
    public static PayrollFilingDto Build(string kind, int year, int? month, string? version, IReadOnlyList<PayrollFilingEmployeeDto> employeeRows)
    {
        ArgumentNullException.ThrowIfNull(employeeRows);
        var tax = employeeRows.Sum(e => Number(e.WithholdingTax));
        return new PayrollFilingDto
        {
            Kind = kind,
            Year = year,
            Month = month,
            Version = version,
            Employees = employeeRows,
            Payments = tax > 0m ? [new PayrollFilingPaymentDto { TaxCode = PayrollFilingKinds.WithholdingTaxCode, Description = "Withholding tax on employment income", Amount = FrontierDecimals.Money(tax) }] : [],
            TotalGrossSalary = FrontierDecimals.Money(employeeRows.Sum(e => Number(e.GrossSalary))),
            TotalWithholdingTax = FrontierDecimals.Money(tax),
            TotalSocialContributions = FrontierDecimals.Money(employeeRows.Sum(e => Number(e.SocialContributions))),
        };
    }

    /// <summary>Reads an amount written by <see cref="FrontierDecimals.Money(decimal)"/>.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The amount.</returns>
    public static decimal Number(string text) => decimal.Parse(text, System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Adds up the final payslips of a range of months of a year.</summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="firstMonth">The first month.</param>
    /// <param name="lastMonth">The last month.</param>
    /// <param name="canton">The canton of work to keep, or <see langword="null"/> for every employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The employees with their totals, by name.</returns>
    public async Task<IReadOnlyList<PayrollFilingEmployeeDto>> CollectAsync(int year, int firstMonth, int lastMonth, string? canton, CancellationToken cancellationToken)
    {
        var finalRuns = await runs.ListAsync(r => r.Year == year && r.Month >= firstMonth && r.Month <= lastMonth && r.Status == PayrollRunStatuses.Final, cancellationToken).ConfigureAwait(false);
        var runIds = finalRuns.Select(r => r.Id).ToList();
        var slips = await payslips.ListAsync(p => runIds.Contains(p.PayrollRunId), cancellationToken).ConfigureAwait(false);
        var slipIds = slips.Select(p => p.Id).ToList();
        var rows = await lines.ListAsync(l => slipIds.Contains(l.PayslipId), cancellationToken).ConfigureAwait(false);
        var linesBySlip = rows.ToLookup(l => l.PayslipId);
        var ids = slips.Select(p => p.EmployeeId).Distinct().ToList();
        var known = await employees.ByIdAsync(ids, cancellationToken).ConfigureAwait(false);
        var stored = (await profiles.ListAsync(p => ids.Contains(p.EmployeeId), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.EmployeeId);
        var result = new List<PayrollFilingEmployeeDto>();
        foreach (var group in slips.GroupBy(p => p.EmployeeId).Where(g => known.ContainsKey(g.Key)))
        {
            var profile = stored.GetValueOrDefault(group.Key);
            if (Wanted(profile, canton))
            {
                result.Add(Present(known[group.Key], profile, FrontierPayslips.Total([.. group], linesBySlip)));
            }
        }

        return [.. result.OrderBy(e => e.EmployeeName, StringComparer.OrdinalIgnoreCase)];
    }

    private static bool Wanted(PayrollEmployeeProfile? profile, string? canton) =>
        canton is null || string.Equals(profile?.WorkCanton, canton, StringComparison.Ordinal);

    private static PayrollFilingEmployeeDto Present(Domain.HumanResources.Employee employee, PayrollEmployeeProfile? profile, FrontierWithholdingAmounts total) => new()
    {
        EmployeeId = employee.Id,
        EmployeeName = employee.FullName,
        AhvNumber = employee.SwissAhvNumber,
        ItalianTaxCode = profile?.ItalianTaxCode,
        WorkCanton = profile?.WorkCanton,
        Payslips = total.Payslips,
        GrossSalary = FrontierDecimals.Money(total.Gross),
        WithholdingTaxBasis = FrontierDecimals.Money(total.Basis),
        WithholdingTax = FrontierDecimals.Money(total.Tax),
        SocialContributions = FrontierDecimals.Money(total.SocialContributions),
    };
}
