// <copyright file="FrontierPayslips.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payroll.Swiss;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Reads the payslips of the closed payroll runs for the frontier documents.</summary>
/// <param name="runs">The payroll runs.</param>
/// <param name="payslips">The payslips.</param>
/// <param name="lines">The payslip lines.</param>
public sealed class FrontierPayslips(
    IRepository<PayrollRunRecord> runs,
    IRepository<PayrollPayslip> payslips,
    IRepository<PayrollPayslipLine> lines)
{
    private static readonly string[] MandatoryContributionCodes =
        [SwissWageTypeCodes.Ahv, SwissWageTypeCodes.Alv, SwissWageTypeCodes.Nbu, SwissWageTypeCodes.Bvg];

    /// <summary>Adds up the payslips of the closed runs of a year, by employee.</summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="employeeId">The employee to narrow to, or <see langword="null"/> for every employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The amounts by employee.</returns>
    public async Task<IReadOnlyDictionary<Guid, FrontierWithholdingAmounts>> ClosedAmountsAsync(int year, Guid? employeeId, CancellationToken cancellationToken)
    {
        var closed = await runs.ListAsync(r => r.Year == year && r.Status == PayrollRunStatuses.Final, cancellationToken).ConfigureAwait(false);
        var runIds = closed.Select(r => r.Id).ToList();
        var slips = await payslips.ListAsync(p => runIds.Contains(p.PayrollRunId) && (employeeId == null || p.EmployeeId == employeeId), cancellationToken).ConfigureAwait(false);
        var slipIds = slips.Select(p => p.Id).ToList();
        var rows = await lines.ListAsync(l => slipIds.Contains(l.PayslipId), cancellationToken).ConfigureAwait(false);
        var linesBySlip = rows.ToLookup(l => l.PayslipId);
        return slips.GroupBy(p => p.EmployeeId).ToDictionary(
            group => group.Key,
            group => Total(group.ToList(), linesBySlip));
    }

    /// <summary>Adds up the payslips of the closed runs of a year for an employee.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The amounts, all zero when the employee has no closed payslip.</returns>
    public async Task<FrontierWithholdingAmounts> ClosedAmountsOfAsync(Guid employeeId, int year, CancellationToken cancellationToken)
    {
        var all = await ClosedAmountsAsync(year, employeeId, cancellationToken).ConfigureAwait(false);
        return all.TryGetValue(employeeId, out var amounts) ? amounts : FrontierWithholdingAmounts.None;
    }

    /// <summary>Finds a payslip of an employee with its lines.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="payslipId">The payslip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payslip and its lines.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The employee has no such payslip.</exception>
    public async Task<(PayrollPayslip Payslip, IReadOnlyList<PayrollPayslipLine> Lines)> FindAsync(Guid employeeId, Guid payslipId, CancellationToken cancellationToken)
    {
        var payslip = (await payslips.ListAsync(p => p.Id == payslipId && p.EmployeeId == employeeId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw PayrollErrors.PayslipNotFound();
        var own = await lines.ListAsync(l => l.PayslipId == payslipId, cancellationToken).ConfigureAwait(false);
        return (payslip, own);
    }

    /// <summary>Adds up the payslips of an employee.</summary>
    /// <param name="group">The payslips.</param>
    /// <param name="linesBySlip">The lines of the payslips.</param>
    /// <returns>The amounts.</returns>
    internal static FrontierWithholdingAmounts Total(IReadOnlyList<PayrollPayslip> group, ILookup<Guid, PayrollPayslipLine> linesBySlip)
    {
        var own = group.SelectMany(p => linesBySlip[p.Id]).ToList();
        return new FrontierWithholdingAmounts(
            FrontierDecimals.Round(group.Sum(p => p.GrossSalary)),
            FrontierDecimals.Round(group.Sum(p => p.WithholdingTaxBasis)),
            FrontierDecimals.Absolute(own.Where(l => string.Equals(l.WageTypeCode, SwissWageTypeCodes.WithholdingTax, StringComparison.Ordinal)).Sum(l => l.Amount)),
            FrontierDecimals.Absolute(own.Where(l => MandatoryContributionCodes.Contains(l.WageTypeCode, StringComparer.Ordinal)).Sum(l => l.Amount)),
            group.Count);
    }
}
