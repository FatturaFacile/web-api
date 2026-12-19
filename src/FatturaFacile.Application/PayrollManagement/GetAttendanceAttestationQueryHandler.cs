// <copyright file="GetAttendanceAttestationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetAttendanceAttestationQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="documents">The frontier documents.</param>
/// <param name="clock">The clock.</param>
public sealed class GetAttendanceAttestationQueryHandler(PayrollEmployees employees, FrontierAttestations documents, IDateTimeProvider clock)
    : IRequestHandler<GetAttendanceAttestationQuery, FrontierAttestationDto>
{
    /// <inheritdoc/>
    public Task<FrontierAttestationDto> Handle(GetAttendanceAttestationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FrontierAttestationDto> HandleCoreAsync(GetAttendanceAttestationQuery request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        return await documents.AttestationAsync(employee, request.Filter.Year ?? clock.UtcNow.Year, cancellationToken).ConfigureAwait(false);
    }
}
