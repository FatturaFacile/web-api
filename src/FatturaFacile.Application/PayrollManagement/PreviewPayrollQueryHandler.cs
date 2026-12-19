// <copyright file="PreviewPayrollQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="PreviewPayrollQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="simulations">The simulations.</param>
/// <param name="clock">The clock.</param>
public sealed class PreviewPayrollQueryHandler(PayrollEmployees employees, PayrollSimulations simulations, IDateTimeProvider clock)
    : IRequestHandler<PreviewPayrollQuery, PayrollSimulatedPayslipDto>
{
    /// <inheritdoc/>
    public Task<PayrollSimulatedPayslipDto> Handle(PreviewPayrollQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollSimulatedPayslipDto> HandleCoreAsync(PreviewPayrollQuery request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId.Value!.Value;
        _ = await employees.RequireAsync(employeeId, cancellationToken).ConfigureAwait(false);
        var target = request.TargetMonth.Value;
        var year = target?.Year ?? clock.UtcNow.Year;
        var month = target?.Month ?? clock.UtcNow.Month;
        var payslips = await simulations.SimulateAsync(year, month, employeeId, cancellationToken).ConfigureAwait(false);
        return payslips.Count == 0 ? throw PayrollErrors.EmployeeNotEmployed() : payslips[0];
    }
}
