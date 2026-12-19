// <copyright file="PayslipDocuments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.PayrollManagement;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Renders the payslips as PDF documents.</summary>
/// <param name="presenter">The payslip presenter.</param>
/// <param name="labels">The labels.</param>
/// <param name="pdf">The PDF renderer.</param>
public sealed class PayslipDocuments(PayrollPayslipPresenter presenter, PayslipLabels labels, ITabularPdfRenderer pdf)
{
    /// <summary>Renders a payslip in the language of the request.</summary>
    /// <param name="payslip">The payslip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public Task<LedgerExportFile> PdfAsync(PayrollPayslip payslip, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payslip);
        return PdfCoreAsync(payslip, cancellationToken);
    }

    private async Task<LedgerExportFile> PdfCoreAsync(PayrollPayslip payslip, CancellationToken cancellationToken)
    {
        var data = (await presenter.PresentAsync([payslip], withLines: true, cancellationToken).ConfigureAwait(false))[payslip.Id];
        var currency = data.Currency ?? "CHF";
        IReadOnlyList<IReadOnlyList<string>> rows =
        [
            .. (data.Lines ?? []).Select(line => (IReadOnlyList<string>)[line.WageTypeCode, line.Description ?? line.WageTypeCode, line.Amount]),
        ];
        IReadOnlyList<string> headers =
        [
            await labels.TextAsync("col_code", cancellationToken).ConfigureAwait(false),
            await labels.TextAsync("col_description", cancellationToken).ConfigureAwait(false),
            await labels.TextAsync("col_amount", cancellationToken).ConfigureAwait(false),
        ];
        IReadOnlyList<string> footer =
        [
            await Line("gross", data.GrossSalary, currency, cancellationToken).ConfigureAwait(false),
            await Line("deductions", data.EmployeeDeductions, currency, cancellationToken).ConfigureAwait(false),
            await Line("net", data.NetSalary, currency, cancellationToken).ConfigureAwait(false),
            await Line("payout", data.PayoutAmount, currency, cancellationToken).ConfigureAwait(false),
            await Line("employer", data.EmployerContributions, currency, cancellationToken).ConfigureAwait(false),
        ];
        var period = string.Create(CultureInfo.InvariantCulture, $"{data.Year:0000}-{data.Month:00}");
        var title = await labels.TextAsync("title", cancellationToken).ConfigureAwait(false) + " " + period;
        var bytes = await pdf.RenderAsync(new TabularPdfDocument(title, data.EmployeeName, headers, rows, footer), 1, cancellationToken).ConfigureAwait(false);
        return new LedgerExportFile(bytes, "application/pdf", "Payslip_" + period + ".pdf");
    }

    private async Task<string> Line(string key, string amount, string currency, CancellationToken cancellationToken) =>
        await labels.TextAsync(key, cancellationToken).ConfigureAwait(false) + ": " + amount + " " + currency;
}
