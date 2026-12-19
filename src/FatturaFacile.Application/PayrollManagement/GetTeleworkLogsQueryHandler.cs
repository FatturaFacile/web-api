// <copyright file="GetTeleworkLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetTeleworkLogsQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="ledger">The work location ledger.</param>
/// <param name="clock">The clock.</param>
public sealed class GetTeleworkLogsQueryHandler(PayrollEmployees employees, FrontierWorkLogs ledger, IDateTimeProvider clock)
    : IRequestHandler<GetTeleworkLogsQuery, FrontierTeleworkLogsDto>
{
    /// <inheritdoc/>
    public Task<FrontierTeleworkLogsDto> Handle(GetTeleworkLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FrontierTeleworkLogsDto> HandleCoreAsync(GetTeleworkLogsQuery request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        var year = request.Filter.Year ?? clock.UtcNow.Year;
        var rows = await ledger.YearAsync(employee.Id, year, cancellationToken).ConfigureAwait(false);
        return ledger.Present(employee, year, rows);
    }
}
