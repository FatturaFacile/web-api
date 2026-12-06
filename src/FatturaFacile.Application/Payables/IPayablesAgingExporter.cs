// <copyright file="IPayablesAgingExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Renders the payables aging as a PDF or a spreadsheet, with the labels of a locale. The default implementation answers 503
/// until a renderer is registered.
/// </summary>
public interface IPayablesAgingExporter
{
    /// <summary>
    /// Renders the aging as a PDF.
    /// </summary>
    /// <param name="report">The report, with its detail lines.</param>
    /// <param name="locale">The language of the labels ("it", "de", "fr" or "en").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public Task<PayablesFile> PdfAsync(PayablesAgingReport report, string locale, CancellationToken cancellationToken);

    /// <summary>
    /// Renders the aging as an Excel workbook.
    /// </summary>
    /// <param name="report">The report, with its detail lines.</param>
    /// <param name="locale">The language of the labels ("it", "de", "fr" or "en").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    public Task<PayablesFile> XlsxAsync(PayablesAgingReport report, string locale, CancellationToken cancellationToken);
}
