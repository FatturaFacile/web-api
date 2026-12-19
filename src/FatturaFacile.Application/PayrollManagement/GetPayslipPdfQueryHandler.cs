// <copyright file="GetPayslipPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetPayslipPdfQuery"/>.</summary>
/// <param name="payslips">The payslips.</param>
/// <param name="documents">The payslip documents.</param>
public sealed class GetPayslipPdfQueryHandler(IRepository<PayrollPayslip> payslips, PayslipDocuments documents) : IRequestHandler<GetPayslipPdfQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(GetPayslipPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(GetPayslipPdfQuery request, CancellationToken cancellationToken)
    {
        var payslip = await payslips.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.PayslipNotFound();
        return await documents.PdfAsync(payslip, cancellationToken).ConfigureAwait(false);
    }
}
