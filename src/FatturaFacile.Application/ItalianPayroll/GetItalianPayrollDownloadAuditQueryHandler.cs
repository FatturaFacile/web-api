// <copyright file="GetItalianPayrollDownloadAuditQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Handles <see cref="GetItalianPayrollDownloadAuditQuery"/>.</summary>
/// <param name="periods">The periods.</param>
/// <param name="distributions">The payslip distributions.</param>
/// <param name="audits">The download audits.</param>
/// <param name="employees">The employees.</param>
public sealed class GetItalianPayrollDownloadAuditQueryHandler(
    IRepository<ItalianPayrollPeriod> periods,
    IRepository<ItalianPayrollDistribution> distributions,
    IRepository<ItalianPayrollDownloadAudit> audits,
    IRepository<Employee> employees)
    : IRequestHandler<GetItalianPayrollDownloadAuditQuery, IReadOnlyList<ItalianPayrollDownloadAuditDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<ItalianPayrollDownloadAuditDto>> Handle(GetItalianPayrollDownloadAuditQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ItalianPayrollDownloadAuditDto>> HandleCoreAsync(GetItalianPayrollDownloadAuditQuery request, CancellationToken cancellationToken)
    {
        var periodId = request.PeriodId;
        if (!await periods.AnyAsync(p => p.Id == periodId, cancellationToken).ConfigureAwait(false))
        {
            throw ItalianPayrollErrors.PeriodNotFound();
        }

        var ids = (await distributions.ListAsync(d => d.PayrollPeriodId == periodId, cancellationToken).ConfigureAwait(false)).Select(d => d.Id).ToList();
        var employeeId = request.EmployeeId;
        var rows = await audits.ListAsync(a => ids.Contains(a.DistributionId) && (employeeId == null || a.EmployeeId == employeeId), cancellationToken).ConfigureAwait(false);
        var people = rows.Select(a => a.EmployeeId).Distinct().ToList();
        var names = (await employees.ListAsync(e => people.Contains(e.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(e => e.Id, e => e.FullName);
        return
        [
            .. rows.OrderByDescending(a => a.OccurredAt).ThenBy(a => a.Id).Select(a => new ItalianPayrollDownloadAuditDto(
                a.Id,
                a.DistributionId,
                a.EmployeeId,
                names.GetValueOrDefault(a.EmployeeId, string.Empty),
                a.DocumentKind,
                a.IpAddress,
                a.UserAgent,
                a.BiometricConfirmed,
                a.OccurredAt)),
        ];
    }
}
