// <copyright file="SimpleTabularPdfRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Common.Interfaces;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.VatCompliance;

namespace FatturaFacile.Infrastructure.Treasury;

/// <summary>
/// The cross-platform text rendering of a tabular document for hosts without the Windows renderer: one line per row, numbered pages.
/// </summary>
public sealed class SimpleTabularPdfRenderer : ITabularPdfRenderer
{
    private const int LineWidth = 90;

    /// <summary>The writer puts the title and a blank line before the body, and each page ends with its number.</summary>
    private const int FirstPageLines = SimplePdfWriter.LinesPerPage - 3;
    private const int NextPageLines = SimplePdfWriter.LinesPerPage - 1;

    /// <inheritdoc/>
    public Task<byte[]> RenderAsync(TabularPdfDocument document, int firstPage, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        cancellationToken.ThrowIfCancellationRequested();
        IEnumerable<string> source =
        [
            document.Subtitle,
            string.Empty,
            string.Join(" | ", document.Headers),
            .. document.Rows.Select(row => string.Join(" | ", row)),
            string.Empty,
            .. document.Footer,
        ];
        var body = new Queue<string>(source.SelectMany(Wrap));
        var lines = new List<string>();
        var page = firstPage;
        var room = FirstPageLines;
        do
        {
            for (var index = 0; index < room; index++)
            {
                lines.Add(body.TryDequeue(out var line) ? line : string.Empty);
            }

            lines.Add(page.ToString(CultureInfo.InvariantCulture));
            page++;
            room = NextPageLines;
        }
        while (body.Count > 0);

        return Task.FromResult(SimplePdfWriter.Write(document.Title, lines));
    }

    private static IEnumerable<string> Wrap(string line) =>
        line.Length == 0 ? [string.Empty] : line.Chunk(LineWidth).Select(part => new string(part));
}
