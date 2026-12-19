// <copyright file="FrontierStatementDocuments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;
using FatturaFacile.Domain.HumanResources;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The PDF of the annual Art. 165 TUIR statement: the figures of the statement as a two column table.</summary>
/// <param name="statements">The statements.</param>
/// <param name="labels">The labels of the documents.</param>
/// <param name="pdf">The tabular PDF renderer.</param>
public sealed class FrontierStatementDocuments(FrontierStatements statements, FrontierLabels labels, ITabularPdfRenderer pdf)
{
    /// <summary>Renders the statement of a year as a PDF in the language of the request.</summary>
    /// <param name="employee">The employee.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="options">The exchange rate of the request and the other income.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public Task<LedgerExportFile> PdfAsync(Employee employee, int year, FrontierStatementOptions options, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(options);
        return PdfCoreAsync(employee, year, options, cancellationToken);
    }

    private async Task<LedgerExportFile> PdfCoreAsync(Employee employee, int year, FrontierStatementOptions options, CancellationToken cancellationToken)
    {
        var data = await statements.StatementAsync(employee, year, options, cancellationToken).ConfigureAwait(false);
        var yes = await labels.TextAsync("yes", cancellationToken).ConfigureAwait(false);
        var no = await labels.TextAsync("no", cancellationToken).ConfigureAwait(false);
        List<IReadOnlyList<string>> rows =
        [
            [await labels.TextAsync("stmt_regime", cancellationToken).ConfigureAwait(false), data.Regime],
            [await labels.TextAsync("stmt_applicable", cancellationToken).ConfigureAwait(false), data.Applicable ? yes : no],
            [await labels.TextAsync("stmt_rate", cancellationToken).ConfigureAwait(false), data.ExchangeRate],
            [await labels.TextAsync("stmt_gross_chf", cancellationToken).ConfigureAwait(false), data.Income.GrossChf],
            [await labels.TextAsync("stmt_gross_eur", cancellationToken).ConfigureAwait(false), data.Income.GrossEur],
            [await labels.TextAsync("stmt_social_eur", cancellationToken).ConfigureAwait(false), data.Income.SocialEur],
            [await labels.TextAsync("stmt_franchigia", cancellationToken).ConfigureAwait(false), data.FranchigiaEur],
            [await labels.TextAsync("stmt_taxable", cancellationToken).ConfigureAwait(false), data.TaxableBaseEur],
            [await labels.TextAsync("stmt_swiss_tax", cancellationToken).ConfigureAwait(false), data.SwissTax.PaidEur],
            [await labels.TextAsync("stmt_irpef", cancellationToken).ConfigureAwait(false), data.Irpef.GrossDueEur],
            [await labels.TextAsync("stmt_credit", cancellationToken).ConfigureAwait(false), data.CreditArt165Eur],
            [await labels.TextAsync("stmt_residual", cancellationToken).ConfigureAwait(false), data.ResidualIrpefEur],
            [await labels.TextAsync("stmt_excess", cancellationToken).ConfigureAwait(false), data.ExcessCreditEur],
        ];
        if (data.Frozen is { } frozen)
        {
            rows.Add([await labels.TextAsync("stmt_frozen", cancellationToken).ConfigureAwait(false), frozen.GeneratedAt]);
        }

        var title = await labels.TextAsync("stmt_title", cancellationToken).ConfigureAwait(false);
        var document = new TabularPdfDocument(
            title + " " + year.ToString(CultureInfo.InvariantCulture),
            employee.FullName,
            await labels.ItemValueHeadersAsync(cancellationToken).ConfigureAwait(false),
            rows,
            []);
        var bytes = await pdf.RenderAsync(document, 1, cancellationToken).ConfigureAwait(false);
        return new LedgerExportFile(bytes, "application/pdf", "Prospetto_art165_" + year.ToString(CultureInfo.InvariantCulture) + ".pdf");
    }
}
