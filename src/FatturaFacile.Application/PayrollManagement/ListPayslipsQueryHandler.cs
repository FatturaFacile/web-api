// <copyright file="ListPayslipsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ListPayslipsQuery"/>.</summary>
/// <param name="payslips">The payslips.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="presenter">The payslip presenter.</param>
public sealed class ListPayslipsQueryHandler(IRepository<PayrollPayslip> payslips, IGridQuery gridQuery, PayrollPayslipPresenter presenter)
    : IRequestHandler<ListPayslipsQuery, GridResult<PayrollPayslipDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PayrollPayslipDto>> Handle(ListPayslipsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PayrollPayslipDto>> HandleCoreAsync(ListPayslipsQuery request, CancellationToken cancellationToken)
    {
        var query = payslips.Query();
        if (request.EmployeeId is { } employeeId)
        {
            query = query.Where(p => p.EmployeeId == employeeId);
        }

        if (request.Year is { } year)
        {
            query = query.Where(p => p.Year == year);
        }

        if (request.Month is { } month)
        {
            query = query.Where(p => p.Month == month);
        }

        var ordered = query.OrderByDescending(p => p.Year).ThenByDescending(p => p.Month).ThenBy(p => p.EmployeeName).ThenBy(p => p.EmployeeId);
        var result = await gridQuery.ExecuteAsync(ordered, PayrollListing.Payslips, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        var presented = await presenter.PresentAsync([.. result.Page?.Items ?? []], withLines: false, cancellationToken).ConfigureAwait(false);
        return result.Map(p => presented[p.Id]);
    }
}
