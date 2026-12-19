// <copyright file="GetPayrollCertificatePdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetPayrollCertificatePdfQuery"/>.</summary>
/// <param name="certificates">The salary certificates.</param>
/// <param name="employees">The employees.</param>
/// <param name="labels">The labels of the document.</param>
/// <param name="pdf">The PDF renderer.</param>
public sealed class GetPayrollCertificatePdfQueryHandler(IRepository<PayrollSalaryCertificate> certificates, PayrollEmployees employees, PayrollCertificateLabels labels, ITabularPdfRenderer pdf)
    : IRequestHandler<GetPayrollCertificatePdfQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(GetPayrollCertificatePdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IEnumerable<(string Box, decimal Amount)> Boxes(PayrollSalaryCertificate certificate)
    {
        yield return ("1", certificate.Box1Salary);
        yield return ("2", certificate.Box2Benefits);
        yield return ("3", certificate.Box3Irregular);
        yield return ("4", certificate.Box4Capital);
        yield return ("7", certificate.Box7Other);
        yield return ("8", certificate.Box8Gross);
        yield return ("9", certificate.Box9SocialContributions);
        yield return ("10", certificate.Box10Pension);
        yield return ("11", certificate.Box11Net);
        yield return ("12", certificate.Box12WithholdingTax);
        yield return ("13", certificate.Box13Expenses);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(GetPayrollCertificatePdfQuery request, CancellationToken cancellationToken)
    {
        var certificate = await certificates.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw PayrollErrors.CertificateNotFound();
        var known = await employees.ByIdAsync([certificate.EmployeeId], cancellationToken).ConfigureAwait(false);
        var name = known.TryGetValue(certificate.EmployeeId, out var employee) ? employee.FullName : certificate.EmployeeId.ToString();
        IReadOnlyList<string> headers =
        [
            await labels.TextAsync("col_box", cancellationToken).ConfigureAwait(false),
            await labels.TextAsync("col_description", cancellationToken).ConfigureAwait(false),
            await labels.TextAsync("col_amount", cancellationToken).ConfigureAwait(false),
        ];
        var rows = new List<IReadOnlyList<string>>();
        foreach (var (box, amount) in Boxes(certificate))
        {
            rows.Add([box, await labels.TextAsync("box_" + box, cancellationToken).ConfigureAwait(false), FrontierDecimals.Money(amount)]);
        }

        var period = certificate.PeriodFrom.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + " - " + certificate.PeriodTo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        IReadOnlyList<string> footer =
        [
            await labels.TextAsync("employee", cancellationToken).ConfigureAwait(false) + ": " + name,
            await labels.TextAsync("period", cancellationToken).ConfigureAwait(false) + ": " + period,
        ];
        var title = await labels.TextAsync("title", cancellationToken).ConfigureAwait(false) + " " + certificate.Year.ToString(CultureInfo.InvariantCulture);
        var bytes = await pdf.RenderAsync(new TabularPdfDocument(title, name, headers, rows, footer), 1, cancellationToken).ConfigureAwait(false);
        return new LedgerExportFile(bytes, "application/pdf", "Salary_certificate_" + certificate.Year.ToString(CultureInfo.InvariantCulture) + ".pdf");
    }
}
