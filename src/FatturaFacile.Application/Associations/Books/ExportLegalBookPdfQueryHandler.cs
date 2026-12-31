// <copyright file="ExportLegalBookPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Ledger.Export;
using MediatR;

namespace FatturaFacile.Application.Associations.Books;

/// <summary>Handles <see cref="ExportLegalBookPdfQuery"/>.</summary>
/// <param name="books">The book builder.</param>
public sealed class ExportLegalBookPdfQueryHandler(LegalBookBuilder books) : IRequestHandler<ExportLegalBookPdfQuery, AssociationFileDto>
{
    private const int LineWidth = 90;

    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(ExportLegalBookPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IEnumerable<string> Wrap(string text) =>
        text.Length == 0 ? [text] : text.ReplaceLineEndings(" ").Chunk(LineWidth).Select(c => new string(c));

    private async Task<AssociationFileDto> HandleCoreAsync(ExportLegalBookPdfQuery request, CancellationToken cancellationToken)
    {
        var book = await books.BuildAsync(request.Book, request.Year, cancellationToken).ConfigureAwait(false);
        var title = book.Year is { } year ? string.Create(CultureInfo.InvariantCulture, $"{book.Title} - {year}") : book.Title;
        List<string> lines = [.. Wrap(string.Join(" | ", book.Headers)), string.Empty];
        foreach (var row in book.Rows)
        {
            lines.AddRange(Wrap(string.Join(" | ", row.Select(v => Convert.ToString(v, CultureInfo.InvariantCulture)))));
        }

        return new AssociationFileDto(SimplePdfWriter.Write(title, lines), "application/pdf", $"{book.Book}.pdf");
    }
}
