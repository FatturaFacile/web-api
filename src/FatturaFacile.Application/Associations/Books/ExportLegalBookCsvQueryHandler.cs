// <copyright file="ExportLegalBookCsvQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Common.Export;
using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Associations.Books;

/// <summary>Handles <see cref="ExportLegalBookCsvQuery"/>.</summary>
/// <param name="books">The book builder.</param>
public sealed class ExportLegalBookCsvQueryHandler(
    LegalBookBuilder books)
    : IRequestHandler<ExportLegalBookCsvQuery, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(ExportLegalBookCsvQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <summary>A text starting with a formula character would run once opened in a spreadsheet.</summary>
    /// <param name="value">The cell value.</param>
    /// <returns>The safe cell value.</returns>
    private static object? Safe(object? value) => value is string text ? LedgerAccountsExporter.Neutralize(text) : value;

    private async Task<AssociationFileDto> HandleCoreAsync(ExportLegalBookCsvQuery request, CancellationToken cancellationToken)
    {
        var book = await books.BuildAsync(request.Book, request.Year, cancellationToken).ConfigureAwait(false);
        var csv = new CsvBuilder();
        csv.Row([.. book.Headers.Cast<object?>().Select(Safe)]);
        foreach (var row in book.Rows)
        {
            csv.Row([.. row.Select(Safe)]);
        }

        byte[] content = [.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(csv.ToString())];
        return new AssociationFileDto(content, "text/csv; charset=utf-8", $"{book.Book}.csv");
    }
}
