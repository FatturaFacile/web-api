// <copyright file="ImportTeleworkAttendanceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="ImportTeleworkAttendanceCommand"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="ledger">The work location ledger.</param>
/// <param name="clock">The clock.</param>
public sealed class ImportTeleworkAttendanceCommandHandler(PayrollEmployees employees, FrontierWorkLogs ledger, IDateTimeProvider clock)
    : IRequestHandler<ImportTeleworkAttendanceCommand, FrontierImportResultDto>
{
    /// <inheritdoc/>
    public Task<FrontierImportResultDto> Handle(ImportTeleworkAttendanceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FrontierImportResultDto> HandleCoreAsync(ImportTeleworkAttendanceCommand request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        return await ledger.ImportAsync(employee, request.Filter.Year ?? clock.UtcNow.Year, cancellationToken).ConfigureAwait(false);
    }
}
