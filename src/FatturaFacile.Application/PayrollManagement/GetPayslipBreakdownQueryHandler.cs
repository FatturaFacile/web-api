// <copyright file="GetPayslipBreakdownQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetPayslipBreakdownQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="statements">The statements.</param>
public sealed class GetPayslipBreakdownQueryHandler(PayrollEmployees employees, FrontierStatements statements)
    : IRequestHandler<GetPayslipBreakdownQuery, FrontierBreakdownDto>
{
    /// <inheritdoc/>
    public Task<FrontierBreakdownDto> Handle(GetPayslipBreakdownQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FrontierBreakdownDto> HandleCoreAsync(GetPayslipBreakdownQuery request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        return await statements.BreakdownAsync(employee, request.PayslipId, request.Options.ExchangeRate, cancellationToken).ConfigureAwait(false);
    }
}
