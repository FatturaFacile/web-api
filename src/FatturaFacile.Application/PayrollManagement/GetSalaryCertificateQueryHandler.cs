// <copyright file="GetSalaryCertificateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetSalaryCertificateQuery"/>.</summary>
/// <param name="employees">The employees.</param>
/// <param name="documents">The frontier documents.</param>
/// <param name="clock">The clock.</param>
public sealed class GetSalaryCertificateQueryHandler(PayrollEmployees employees, FrontierCertificates documents, IDateTimeProvider clock)
    : IRequestHandler<GetSalaryCertificateQuery, FrontierCertificateDto>
{
    /// <inheritdoc/>
    public Task<FrontierCertificateDto> Handle(GetSalaryCertificateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FrontierCertificateDto> HandleCoreAsync(GetSalaryCertificateQuery request, CancellationToken cancellationToken)
    {
        var employee = await employees.RequireAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
        return await documents.CertificateAsync(employee, request.Filter.Year ?? clock.UtcNow.Year, cancellationToken).ConfigureAwait(false);
    }
}
