// <copyright file="GeneratePayrollCertificatesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GeneratePayrollCertificatesCommand"/>.</summary>
/// <param name="runs">The payroll runs.</param>
/// <param name="payslips">The payslips.</param>
/// <param name="lines">The payslip lines.</param>
/// <param name="certificates">The salary certificates.</param>
/// <param name="employees">The employees.</param>
/// <param name="tenant">The current company.</param>
/// <param name="clock">The clock.</param>
public sealed class GeneratePayrollCertificatesCommandHandler(
    IRepository<PayrollRunRecord> runs,
    IRepository<PayrollPayslip> payslips,
    IRepository<PayrollPayslipLine> lines,
    IRepository<PayrollSalaryCertificate> certificates,
    PayrollEmployees employees,
    ITenantProvider tenant,
    IDateTimeProvider clock) : IRequestHandler<GeneratePayrollCertificatesCommand, PayrollCertificatesGeneratedDto>
{
    /// <inheritdoc/>
    public Task<PayrollCertificatesGeneratedDto> Handle(GeneratePayrollCertificatesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Year.Value!.Value, cancellationToken);
    }

    private async Task<PayrollCertificatesGeneratedDto> HandleCoreAsync(int year, CancellationToken cancellationToken)
    {
        var finalRuns = await runs.ListAsync(r => r.Year == year && r.Status == PayrollRunStatuses.Final, cancellationToken).ConfigureAwait(false);
        var runIds = finalRuns.Select(r => r.Id).ToList();
        if (runIds.Count == 0)
        {
            return new PayrollCertificatesGeneratedDto(0);
        }

        var slips = await payslips.ListAsync(p => runIds.Contains(p.PayrollRunId), cancellationToken).ConfigureAwait(false);
        var slipIds = slips.Select(p => p.Id).ToList();
        var linesBySlip = (await lines.ListAsync(l => slipIds.Contains(l.PayslipId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.PayslipId);
        var known = await employees.ByIdAsync([.. slips.Select(p => p.EmployeeId).Distinct()], cancellationToken).ConfigureAwait(false);
        foreach (var old in await certificates.ListAsync(c => c.Year == year, cancellationToken).ConfigureAwait(false))
        {
            certificates.Remove(old);
        }

        var yearStart = new DateOnly(year, 1, 1);
        var yearEnd = new DateOnly(year, 12, 31);
        var count = 0;
        foreach (var group in slips.GroupBy(p => p.EmployeeId))
        {
            _ = known.TryGetValue(group.Key, out var employee);
            var certificate = new PayrollSalaryCertificate
            {
                EmployeeId = group.Key,
                Year = year,
                PeriodFrom = employee is not null && employee.HireDate > yearStart ? employee.HireDate : yearStart,
                PeriodTo = employee?.TerminationDate is { } exit && exit < yearEnd ? exit : yearEnd,
                GeneratedAt = clock.UtcNow,
            };
            PayrollCertificateBoxes.Fill(certificate, [.. group.SelectMany(p => linesBySlip[p.Id])]);
            certificate.AssignTenant(tenant.TenantId);
            await certificates.AddAsync(certificate, cancellationToken).ConfigureAwait(false);
            count++;
        }

        return new PayrollCertificatesGeneratedDto(count);
    }
}
