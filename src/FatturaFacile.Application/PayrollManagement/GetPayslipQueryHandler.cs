// <copyright file="GetPayslipQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetPayslipQuery"/>.</summary>
/// <param name="payslips">The payslips.</param>
/// <param name="presenter">The payslip presenter.</param>
public sealed class GetPayslipQueryHandler(IRepository<PayrollPayslip> payslips, PayrollPayslipPresenter presenter) : IRequestHandler<GetPayslipQuery, PayrollPayslipDto>
{
    /// <inheritdoc/>
    public Task<PayrollPayslipDto> Handle(GetPayslipQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollPayslipDto> HandleCoreAsync(GetPayslipQuery request, CancellationToken cancellationToken)
    {
        var payslip = await payslips.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.PayslipNotFound();
        var presented = await presenter.PresentAsync([payslip], withLines: true, cancellationToken).ConfigureAwait(false);
        return presented[payslip.Id];
    }
}
