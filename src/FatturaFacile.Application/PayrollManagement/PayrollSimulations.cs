// <copyright file="PayrollSimulations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Calculates the payslips of a month without storing them.</summary>
/// <param name="bases">The loader of the calculation basis.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PayrollSimulations(PayrollMonthBases bases, IMapper mapper)
{
    /// <summary>Calculates the payslips of the employees employed in a month.</summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="month">The month (1-12).</param>
    /// <param name="employeeId">Narrows the calculation to an employee.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The payslips, by employee name.</returns>
    public async Task<IReadOnlyList<PayrollSimulatedPayslipDto>> SimulateAsync(int year, int month, Guid? employeeId, CancellationToken cancellationToken)
    {
        var loaded = await bases.LoadAsync(year, month, employeeId, cancellationToken).ConfigureAwait(false);
        return
        [
            .. loaded
                .Select(basis => PayrollMonthCalculator.Calculate(basis, year, month))
                .OfType<PayrollMonthResult>()
                .Select(result => mapper.Map<PayrollSimulatedPayslipDto>(result.Payslip) with { Lines = [.. result.Lines.Select(mapper.Map<PayrollSimulatedLineDto>)] }),
        ];
    }
}
