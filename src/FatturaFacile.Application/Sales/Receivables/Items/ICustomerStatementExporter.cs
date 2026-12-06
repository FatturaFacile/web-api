// <copyright file="ICustomerStatementExporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Renders a customer statement as a document (Laravel "CustomerStatementExporter"). The default implementation reports that
/// no renderer is configured.
/// </summary>
public interface ICustomerStatementExporter
{
    /// <summary>
    /// Renders the statement as a PDF.
    /// </summary>
    /// <param name="statement">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file (statement-{to}.pdf).</returns>
    public Task<StatementFile> PdfAsync(CustomerStatementDto statement, CancellationToken cancellationToken);

    /// <summary>
    /// Renders the statement as a spreadsheet.
    /// </summary>
    /// <param name="statement">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file (statement-{to}.xlsx).</returns>
    public Task<StatementFile> XlsxAsync(CustomerStatementDto statement, CancellationToken cancellationToken);
}
