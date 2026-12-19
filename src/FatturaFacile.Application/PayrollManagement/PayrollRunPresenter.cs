// <copyright file="PayrollRunPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Builds the resources of the payroll runs.</summary>
/// <param name="payslips">The payslips.</param>
/// <param name="events">The trail of the runs.</param>
/// <param name="payslipPresenter">The presenter of the payslips.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PayrollRunPresenter(IRepository<PayrollPayslip> payslips, IRepository<PayrollRunEvent> events, PayrollPayslipPresenter payslipPresenter, IMapper mapper)
{
    /// <summary>Presents runs with their totals; the detail adds the payslips and the trail.</summary>
    /// <param name="runs">The runs.</param>
    /// <param name="detail">Whether to add the payslips and the trail.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resources by run.</returns>
    public Task<IReadOnlyDictionary<Guid, PayrollRunDto>> PresentAsync(IReadOnlyCollection<PayrollRunRecord> runs, bool detail, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(runs);
        return PresentCoreAsync(runs, detail, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, PayrollRunDto>> PresentCoreAsync(IReadOnlyCollection<PayrollRunRecord> runs, bool detail, CancellationToken cancellationToken)
    {
        var result = new Dictionary<Guid, PayrollRunDto>();
        if (runs.Count == 0)
        {
            return result;
        }

        var ids = runs.Select(r => r.Id).ToList();
        var slips = (await payslips.ListAsync(p => ids.Contains(p.PayrollRunId), cancellationToken).ConfigureAwait(false)).ToLookup(p => p.PayrollRunId);
        var trail = detail
            ? (await events.ListAsync(e => ids.Contains(e.PayrollRunId), cancellationToken).ConfigureAwait(false)).OrderBy(e => e.OccurredAt).ThenBy(e => e.Id).ToLookup(e => e.PayrollRunId)
            : null;
        var presented = detail
            ? await payslipPresenter.PresentAsync([.. slips.SelectMany(g => g)], withLines: false, cancellationToken).ConfigureAwait(false)
            : null;
        foreach (var run in runs)
        {
            var own = slips[run.Id].ToList();
            var totals = PayrollRunTotals.Of(own);
            result[run.Id] = mapper.Map<PayrollRunDto>(run) with
            {
                EmployeesCount = totals.Employees,
                TotalGross = FrontierDecimals.Money(totals.Gross),
                TotalNet = FrontierDecimals.Money(totals.Net),
                Payslips = presented is null ? null : [.. own.OrderBy(p => p.EmployeeName, StringComparer.OrdinalIgnoreCase).Select(p => presented[p.Id])],
                Events = trail is null ? null : [.. trail[run.Id].Select(mapper.Map<PayrollRunEventDto>)],
            };
        }

        return result;
    }
}
