// <copyright file="ExportCustomerStatementQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Builds the statement of a customer and renders it as a PDF or a spreadsheet.
/// </summary>
/// <param name="builder">The statement builder.</param>
/// <param name="exporter">The document renderer.</param>
public sealed class ExportCustomerStatementQueryHandler(
    CustomerStatementBuilder builder,
    ICustomerStatementExporter exporter)
    : IRequestHandler<ExportCustomerStatementQuery, StatementFile>
{
    /// <inheritdoc />
    public Task<StatementFile> Handle(ExportCustomerStatementQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<StatementFile> HandleCoreAsync(ExportCustomerStatementQuery request, CancellationToken cancellationToken)
    {

        var filter = request.Filter;
        var statement = await builder.BuildAsync(
            request.CustomerId,
            ReceivablesFilterParser.Day(filter.From),
            ReceivablesFilterParser.Day(filter.To),
            ReceivablesFilterParser.Text(filter.Currency),
            cancellationToken).ConfigureAwait(false);
        return await (request.Spreadsheet
            ? exporter.XlsxAsync(statement, cancellationToken)
            : exporter.PdfAsync(statement, cancellationToken)).ConfigureAwait(false);
    }
}
