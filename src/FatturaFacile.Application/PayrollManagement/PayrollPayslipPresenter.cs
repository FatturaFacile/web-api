// <copyright file="PayrollPayslipPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Builds the payslips as returned to clients: the currency of the run, the name of the employee and, on request, the lines.</summary>
/// <param name="runs">The runs.</param>
/// <param name="lines">The lines.</param>
/// <param name="employees">The employees.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PayrollPayslipPresenter(IRepository<PayrollRunRecord> runs, IRepository<PayrollPayslipLine> lines, PayrollEmployees employees, IMapper mapper)
{
    /// <summary>Builds the payslips.</summary>
    /// <param name="payslips">The payslips.</param>
    /// <param name="withLines">Whether to add the lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payslips by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, PayrollPayslipDto>> PresentAsync(IReadOnlyCollection<PayrollPayslip> payslips, bool withLines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payslips);
        return PresentCoreAsync(payslips, withLines, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, PayrollPayslipDto>> PresentCoreAsync(IReadOnlyCollection<PayrollPayslip> payslips, bool withLines, CancellationToken cancellationToken)
    {
        if (payslips.Count == 0)
        {
            return new Dictionary<Guid, PayrollPayslipDto>();
        }

        var runIds = payslips.Select(p => p.PayrollRunId).Distinct().ToList();
        var currencies = (await runs.ListAsync(r => runIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id, r => r.Currency);
        var people = await employees.ByIdAsync([.. payslips.Select(p => p.EmployeeId).Distinct()], cancellationToken).ConfigureAwait(false);
        var payslipIds = payslips.Select(p => p.Id).ToList();
        var byPayslip = withLines
            ? (await lines.ListAsync(l => payslipIds.Contains(l.PayslipId), cancellationToken).ConfigureAwait(false))
                .OrderBy(l => l.SortOrder).ThenBy(l => l.WageTypeCode, StringComparer.Ordinal)
                .ToLookup(l => l.PayslipId)
            : null;

        var result = new Dictionary<Guid, PayrollPayslipDto>();
        foreach (var payslip in payslips)
        {
            var name = payslip.EmployeeName.Length > 0 ? payslip.EmployeeName : people.GetValueOrDefault(payslip.EmployeeId)?.FullName ?? string.Empty;
            result[payslip.Id] = mapper.Map<PayrollPayslipDto>(payslip) with
            {
                EmployeeName = name,
                Currency = currencies.GetValueOrDefault(payslip.PayrollRunId),
                Lines = byPayslip is null ? null : [.. byPayslip[payslip.Id].Select(mapper.Map<PayrollPayslipLineDto>)],
            };
        }

        return result;
    }
}
