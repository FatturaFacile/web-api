// <copyright file="GetAttendanceAttestationPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetAttendanceAttestationPdfQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="documents">The frontier documents.</param>
/// <param name="clock">The clock.</param>
public sealed class GetAttendanceAttestationPdfQueryHandler(PayrollEmployees employees, FrontierAttestations documents, IDateTimeProvider clock)
    : IRequestHandler<GetAttendanceAttestationPdfQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(GetAttendanceAttestationPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(GetAttendanceAttestationPdfQuery request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        return await documents.AttestationPdfAsync(employee, request.Filter.Year ?? clock.UtcNow.Year, cancellationToken).ConfigureAwait(false);
    }
}
