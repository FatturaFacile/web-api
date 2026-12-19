// <copyright file="GetLabourBookQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;
using MediatR;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetLabourBookQuery"/>.</summary>
/// <param name="runs">The shared steps of the run routes.</param>
/// <param name="presenter">The presenter of the payslips.</param>
/// <param name="labels">The labels of the documents.</param>
/// <param name="pdf">The PDF renderer.</param>
public sealed class GetLabourBookQueryHandler(PayrollRuns runs, PayrollPayslipPresenter presenter, PayslipLabels labels, ITabularPdfRenderer pdf)
    : IRequestHandler<GetLabourBookQuery, LedgerExportFile>
{
    /// <inheritdoc/>
    public Task<LedgerExportFile> Handle(GetLabourBookQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LedgerExportFile> HandleCoreAsync(GetLabourBookQuery request, CancellationToken cancellationToken)
    {
        var run = await runs.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var slips = await runs.PayslipsOfAsync(run.Id, cancellationToken).ConfigureAwait(false);
        var presented = await presenter.PresentAsync(slips, withLines: false, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<string> headers =
        [
            await labels.TextAsync("col_employee", cancellationToken).ConfigureAwait(false),
            await labels.TextAsync("gross", cancellationToken).ConfigureAwait(false),
            await labels.TextAsync("deductions", cancellationToken).ConfigureAwait(false),
            await labels.TextAsync("net", cancellationToken).ConfigureAwait(false),
            await labels.TextAsync("employer", cancellationToken).ConfigureAwait(false),
        ];
        IReadOnlyList<IReadOnlyList<string>> rows =
        [
            .. slips.Select(p => presented[p.Id]).Select(d => (IReadOnlyList<string>)[d.EmployeeName, d.GrossSalary, d.EmployeeDeductions, d.NetSalary, d.EmployerContributions]),
        ];
        var totals = PayrollRunTotals.Of(slips);
        IReadOnlyList<string> footer =
        [
            await labels.TextAsync("gross", cancellationToken).ConfigureAwait(false) + ": " + FrontierDecimals.Money(totals.Gross) + " " + run.Currency,
            await labels.TextAsync("net", cancellationToken).ConfigureAwait(false) + ": " + FrontierDecimals.Money(totals.Net) + " " + run.Currency,
        ];
        var period = string.Create(CultureInfo.InvariantCulture, $"{run.Year:0000}-{run.Month:00}");
        var title = await labels.TextAsync("labour_book", cancellationToken).ConfigureAwait(false) + " " + period;
        var bytes = await pdf.RenderAsync(new TabularPdfDocument(title, run.Status, headers, rows, footer), 1, cancellationToken).ConfigureAwait(false);
        return new LedgerExportFile(bytes, "application/pdf", "Labour_book_" + period + ".pdf");
    }
}
