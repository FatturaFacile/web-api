// <copyright file="GetTaxCertificateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetTaxCertificateQuery"/>.</summary>
/// <param name="filings">The payroll filings.</param>
public sealed class GetTaxCertificateQueryHandler(PayrollFilings filings) : IRequestHandler<GetTaxCertificateQuery, PayrollFilingDto>
{
    /// <inheritdoc/>
    public Task<PayrollFilingDto> Handle(GetTaxCertificateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollFilingDto> HandleCoreAsync(GetTaxCertificateQuery request, CancellationToken cancellationToken)
    {
        var year = request.Year!.Value;
        var employees = await filings.CollectAsync(year, 1, 12, canton: null, cancellationToken).ConfigureAwait(false);
        return PayrollFilings.Build(PayrollFilingKinds.TaxCertificate, year, month: null, request.Version ?? SalaryDeclarationVersions.Default, employees);
    }
}
