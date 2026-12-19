// <copyright file="SimulatePayrollQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SimulatePayrollQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="simulations">The simulations.</param>
/// <param name="clock">The clock.</param>
public sealed class SimulatePayrollQueryHandler(PayrollEmployees employees, PayrollSimulations simulations, IDateTimeProvider clock)
    : IRequestHandler<SimulatePayrollQuery, IReadOnlyList<PayrollSimulatedPayslipDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PayrollSimulatedPayslipDto>> Handle(SimulatePayrollQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PayrollSimulatedPayslipDto>> HandleCoreAsync(SimulatePayrollQuery request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId.Value;
        if (employeeId is { } id)
        {
            _ = await employees.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        }

        var now = clock.UtcNow;
        return await simulations.SimulateAsync(now.Year, now.Month, employeeId, cancellationToken).ConfigureAwait(false);
    }
}
