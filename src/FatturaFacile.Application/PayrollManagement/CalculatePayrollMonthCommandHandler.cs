// <copyright file="CalculatePayrollMonthCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="CalculatePayrollMonthCommand"/>: the payslips of the month are replaced by the calculated ones.</summary>
/// <param name="runs">The payroll runs.</param>
/// <param name="payslips">The payslips.</param>
/// <param name="lines">The payslip lines.</param>
/// <param name="shared">The shared steps of the run routes.</param>
/// <param name="bases">The loader of the calculation basis.</param>
/// <param name="presenter">The presenter of the runs.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class CalculatePayrollMonthCommandHandler(
    IRepository<PayrollRunRecord> runs,
    IRepository<PayrollPayslip> payslips,
    IRepository<PayrollPayslipLine> lines,
    PayrollRuns shared,
    PayrollMonthBases bases,
    PayrollRunPresenter presenter,
    ITenantProvider tenant,
    IDateTimeProvider clock)
    : IRequestHandler<CalculatePayrollMonthCommand, PayrollRunDto>
{
    /// <inheritdoc/>
    public Task<PayrollRunDto> Handle(CalculatePayrollMonthCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollRunDto> HandleCoreAsync(CalculatePayrollMonthCommand request, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var year = request.Year.Value ?? now.Year;
        var month = request.Month.Value ?? now.Month;
        var results = (await bases.LoadAsync(year, month, employeeId: null, cancellationToken).ConfigureAwait(false))
            .Select(basis => PayrollMonthCalculator.Calculate(basis, year, month))
            .OfType<PayrollMonthResult>()
            .ToList();
        if (results.Count == 0)
        {
            throw PayrollErrors.NoEmployeesInMonth();
        }

        var run = (await runs.ListAsync(r => r.Year == year && r.Month == month, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (run?.Status is not null and not (PayrollRunStatuses.Draft or PayrollRunStatuses.Calculated))
        {
            throw PayrollErrors.RunLocked();
        }

        var isNew = run is null;
        run ??= new PayrollRunRecord { Year = year, Month = month };
        run.Status = PayrollRunStatuses.Calculated;
        run.CalculatedAt = now;
        run.PaymentDate = request.PaymentDate.Value ?? run.PaymentDate ?? new DateOnly(year, month, DateTime.DaysInMonth(year, month));
        if (isNew)
        {
            run.AssignTenant(tenant.TenantId);
            await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            runs.Update(run);
            await RemovePayslipsAsync(run.Id, cancellationToken).ConfigureAwait(false);
        }

        foreach (var result in results)
        {
            result.Payslip.PayrollRunId = run.Id;
            result.Payslip.AssignTenant(tenant.TenantId);
            await payslips.AddAsync(result.Payslip, cancellationToken).ConfigureAwait(false);
            foreach (var line in result.Lines)
            {
                line.AssignTenant(tenant.TenantId);
                await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            }
        }

        var totals = PayrollRunTotals.Of([.. results.Select(r => r.Payslip)]);
        await shared.RecordAsync(run, PayrollRunEventActions.Calculated, reason: null, totals, cancellationToken).ConfigureAwait(false);
        var presented = (await presenter.PresentAsync([run], detail: false, cancellationToken).ConfigureAwait(false))[run.Id];
        return presented with { EmployeesCount = totals.Employees, TotalGross = FrontierDecimals.Money(totals.Gross), TotalNet = FrontierDecimals.Money(totals.Net) };
    }

    private async Task RemovePayslipsAsync(Guid runId, CancellationToken cancellationToken)
    {
        var old = await payslips.ListAsync(p => p.PayrollRunId == runId, cancellationToken).ConfigureAwait(false);
        var ids = old.Select(p => p.Id).ToList();
        foreach (var line in await lines.ListAsync(l => ids.Contains(l.PayslipId), cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(line);
        }

        foreach (var payslip in old)
        {
            payslips.Remove(payslip);
        }
    }
}
