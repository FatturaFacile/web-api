// <copyright file="ListMyPayslipsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.SelfService;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Handles <see cref="ListMyPayslipsQuery"/>.</summary>
/// <param name="own">The employee of the caller.</param>
/// <param name="distributions">The payslip distributions.</param>
/// <param name="periods">The periods.</param>
public sealed class ListMyPayslipsQueryHandler(OwnEmployee own, IRepository<ItalianPayrollDistribution> distributions, IRepository<ItalianPayrollPeriod> periods)
    : IRequestHandler<ListMyPayslipsQuery, IReadOnlyList<MyPayslipDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<MyPayslipDto>> Handle(ListMyPayslipsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<MyPayslipDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var employee = await own.GetAsync(cancellationToken).ConfigureAwait(false);
        var employeeId = employee.Id;
        var rows = await distributions.ListAsync(d => d.EmployeeId == employeeId && (d.CedolinoPdfDocumentId != null || d.CuPdfDocumentId != null), cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(d => d.PayrollPeriodId).Distinct().ToList();
        var months = (await periods.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        return
        [
            .. rows
                .Where(d => months.ContainsKey(d.PayrollPeriodId))
                .Select(d => (Row: d, Month: months[d.PayrollPeriodId]))
                .OrderByDescending(x => x.Month.Year)
                .ThenByDescending(x => x.Month.Month)
                .Select(x => new MyPayslipDto
                {
                    Id = x.Row.Id,
                    PayrollPeriodId = x.Row.PayrollPeriodId,
                    Year = x.Month.Year,
                    Month = x.Month.Month,
                    NetAmount = ItalianPayrollAmounts.Text(x.Row.NetAmount),
                    HasCedolino = x.Row.CedolinoPdfDocumentId is not null,
                    HasCu = x.Row.CuPdfDocumentId is not null,
                    ViewedAt = x.Row.ViewedByEmployeeAt,
                }),
        ];
    }
}
