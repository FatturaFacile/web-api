// <copyright file="GetPayrollCertificateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetPayrollCertificateQuery"/>.</summary>
/// <param name="certificates">The salary certificates.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetPayrollCertificateQueryHandler(IRepository<PayrollSalaryCertificate> certificates, IMapper mapper)
    : IRequestHandler<GetPayrollCertificateQuery, PayrollSalaryCertificateDto>
{
    /// <inheritdoc/>
    public Task<PayrollSalaryCertificateDto> Handle(GetPayrollCertificateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollSalaryCertificateDto> HandleCoreAsync(GetPayrollCertificateQuery request, CancellationToken cancellationToken)
    {
        var certificate = await certificates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.CertificateNotFound();
        return mapper.Map<PayrollSalaryCertificateDto>(certificate);
    }
}
