// <copyright file="SaveTeleworkLogsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="SaveTeleworkLogsCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="ledger">The work location ledger.</param>
public sealed class SaveTeleworkLogsCommandHandler(PayrollEmployees employees, FrontierWorkLogs ledger)
    : IRequestHandler<SaveTeleworkLogsCommand, FrontierTeleworkLogsDto>
{
    /// <inheritdoc/>
    public Task<FrontierTeleworkLogsDto> Handle(SaveTeleworkLogsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FrontierTeleworkLogsDto> HandleCoreAsync(SaveTeleworkLogsCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        return await ledger.SaveAsync(employee, request.Year.Value!.Value, request.Logs.Value!, cancellationToken).ConfigureAwait(false);
    }
}
