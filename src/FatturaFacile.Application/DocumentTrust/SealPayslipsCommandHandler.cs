// <copyright file="SealPayslipsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.PayrollManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Handles <see cref="SealPayslipsCommand"/>: the PDF of every payslip of the month is kept in a package of the class payslip.</summary>
/// <param name="payslips">The payslips.</param>
/// <param name="documents">The payslip documents.</param>
/// <param name="writer">The seal writer.</param>
public sealed class SealPayslipsCommandHandler(IRepository<PayrollPayslip> payslips, PayslipDocuments documents, PreservationSealWriter writer)
    : IRequestHandler<SealPayslipsCommand, PreservationSealDto>
{
    /// <inheritdoc/>
    public Task<PreservationSealDto> Handle(SealPayslipsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationSealDto> HandleCoreAsync(SealPayslipsCommand request, CancellationToken cancellationToken)
    {
        var year = request.Year!.Value;
        var month = request.Month!.Value;
        var rows = (await payslips.ListAsync(p => p.Year == year && p.Month == month, cancellationToken).ConfigureAwait(false))
            .OrderBy(p => p.EmployeeName, StringComparer.Ordinal)
            .ThenBy(p => p.Id)
            .ToList();
        if (rows.Count == 0)
        {
            throw TrustErrors.NothingToSeal();
        }

        var first = new DateOnly(year, month, 1);
        var last = first.AddMonths(1).AddDays(-1);
        var number = string.Create(CultureInfo.InvariantCulture, $"{year:D4}-{month:D2}");
        var files = new List<PreservationSealFile>(rows.Count);
        foreach (var payslip in rows)
        {
            var pdf = await documents.PdfAsync(payslip, cancellationToken).ConfigureAwait(false);
            files.Add(new PreservationSealFile(
                PreservationSourceTypes.Payslip,
                payslip.Id,
                pdf.FileName,
                pdf.ContentType,
                pdf.Content,
                last,
                number,
                string.IsNullOrWhiteSpace(payslip.EmployeeName) ? null : payslip.EmployeeName));
        }

        return await writer.SealAsync(
            new PreservationSealRequest(PreservationDocumentClasses.Payslip, "Payslips " + number, first, last, request.PackageId, request.FolderId, files),
            cancellationToken).ConfigureAwait(false);
    }
}
