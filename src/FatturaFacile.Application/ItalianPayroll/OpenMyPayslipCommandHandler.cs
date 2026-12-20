// <copyright file="OpenMyPayslipCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.HumanResources.SelfService;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.ItalianPayroll;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Handles <see cref="OpenMyPayslipCommand"/>: only the employee the payslip was handed to can open it.</summary>
/// <param name="own">The employee of the caller.</param>
/// <param name="distributions">The payslip distributions.</param>
/// <param name="documents">The documents.</param>
/// <param name="periods">The periods.</param>
/// <param name="audits">The download audits.</param>
/// <param name="vault">The encrypted vault.</param>
/// <param name="tenant">The current company.</param>
/// <param name="clock">The clock.</param>
public sealed class OpenMyPayslipCommandHandler(
    OwnEmployee own,
    IRepository<ItalianPayrollDistribution> distributions,
    IRepository<ItalianPayrollDocument> documents,
    IRepository<ItalianPayrollPeriod> periods,
    IRepository<ItalianPayrollDownloadAudit> audits,
    IDmsVault vault,
    ITenantProvider tenant,
    IDateTimeProvider clock)
    : IRequestHandler<OpenMyPayslipCommand, LedgerExportFile>
{
    private const string PdfType = "application/pdf";

    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(OpenMyPayslipCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(OpenMyPayslipCommand request, CancellationToken cancellationToken)
    {
        var employee = await own.GetAsync(cancellationToken).ConfigureAwait(false);
        var distribution = await distributions.GetByIdAsync(request.DistributionId, cancellationToken).ConfigureAwait(false);
        if (distribution is null || distribution.EmployeeId != employee.Id)
        {
            throw ItalianPayrollErrors.DistributionNotFound();
        }

        var kind = request.DocumentKind!;
        var documentId = string.Equals(kind, ItalianPayrollDocumentKinds.Cu, StringComparison.Ordinal) ? distribution.CuPdfDocumentId : distribution.CedolinoPdfDocumentId;
        var document = documentId is { } id ? await documents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var tenantId = tenant.TenantId ?? throw ItalianPayrollErrors.DocumentNotFound();
        var content = (document is null ? null : await vault.ReadAsync(tenantId, document.Path, cancellationToken).ConfigureAwait(false))
            ?? throw ItalianPayrollErrors.DocumentNotFound();

        var now = clock.UtcNow;
        var audit = new ItalianPayrollDownloadAudit
        {
            DistributionId = distribution.Id,
            EmployeeId = employee.Id,
            DocumentKind = kind,
            IpAddress = request.IpAddress,
            UserAgent = request.UserAgent,
            BiometricConfirmed = request.BiometricConfirmed ?? false,
            OccurredAt = now,
        };
        audit.AssignTenant(tenantId);
        await audits.AddAsync(audit, cancellationToken).ConfigureAwait(false);
        if (distribution.ViewedByEmployeeAt is null)
        {
            distribution.ViewedByEmployeeAt = now;
            distribution.ViewedFromIp = request.IpAddress;
            distributions.Update(distribution);
        }

        var period = await periods.GetByIdAsync(distribution.PayrollPeriodId, cancellationToken).ConfigureAwait(false);
        var suffix = period is null ? distribution.Id.ToString("N") : string.Create(CultureInfo.InvariantCulture, $"{period.Year:0000}-{period.Month:00}");
        return new LedgerExportFile(content, PdfType, $"{kind}-{suffix}.pdf");
    }
}
