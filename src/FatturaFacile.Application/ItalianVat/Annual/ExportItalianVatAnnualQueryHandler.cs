// <copyright file="ExportItalianVatAnnualQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Annual;

/// <summary>
/// Exports the summary of a calculated year.
/// </summary>
/// <param name="builder">The builder.</param>
/// <param name="renderer">The renderer.</param>
public sealed class ExportItalianVatAnnualQueryHandler(ItalianVatAnnualSummaryBuilder builder, IItalianVatAnnualSummaryRenderer renderer)
    : IRequestHandler<ExportItalianVatAnnualQuery, ItalianVatAnnualExport>
{
    /// <inheritdoc />
    public Task<ItalianVatAnnualExport> Handle(ExportItalianVatAnnualQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ItalianVatAnnualExport FileOf(int year, string extension, string contentType, ReadOnlyMemory<byte> content) =>
        new(Summary: null, new ItalianVatExportFile(string.Create(CultureInfo.InvariantCulture, $"riepilogo-iva-annuale-{year}.{extension}"), contentType, content));

    private async Task<ItalianVatAnnualExport> HandleCoreAsync(ExportItalianVatAnnualQuery query, CancellationToken cancellationToken)
    {
        var summary = await builder.BuildAsync(query.Year, cancellationToken).ConfigureAwait(false);
        return query.Format switch
        {
            "json" => new ItalianVatAnnualExport(summary, File: null),
            "pdf" => FileOf(query.Year, "pdf", "application/pdf", await renderer.RenderAsync(summary, cancellationToken).ConfigureAwait(false)),
            _ => FileOf(query.Year, "xml", "application/xml; charset=UTF-8", Encoding.UTF8.GetBytes(ItalianVatAnnualXmlWriter.Write(summary))),
        };
    }
}
