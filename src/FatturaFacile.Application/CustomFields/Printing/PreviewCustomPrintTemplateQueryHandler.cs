// <copyright file="PreviewCustomPrintTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Handles <see cref="PreviewCustomPrintTemplateQuery"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="builder">The builder.</param>
/// <param name="renderer">The renderer.</param>
public sealed class PreviewCustomPrintTemplateQueryHandler(
    CustomPrintTemplates templates,
    PrintDocumentDataBuilder builder,
    CustomPrintRenderer renderer) : IRequestHandler<PreviewCustomPrintTemplateQuery, PrintedDocument>
{
    /// <inheritdoc/>
    public Task<PrintedDocument> Handle(PreviewCustomPrintTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintedDocument> HandleCoreAsync(PreviewCustomPrintTemplateQuery request, CancellationToken cancellationToken)
    {
        var type = request.DocumentType!;
        var layout = request.Template is { } unsaved
            ? PrintTemplateLayout.Of(unsaved)
            : PrintTemplateLayout.Of(await templates.GetAsync(request.TemplateId!.Value, cancellationToken).ConfigureAwait(false));
        var data = request.DocumentId is { } id
            ? await builder.ForDocumentAsync(type, id, request.Locale, cancellationToken).ConfigureAwait(false)
            : await builder.SampleAsync(type, request.Locale, cancellationToken).ConfigureAwait(false);
        return string.Equals(request.Format, "html", StringComparison.Ordinal)
            ? new PrintedDocument(Encoding.UTF8.GetBytes(CustomPrintRenderer.Html(layout, data)), PrintedDocument.Html, "preview.html")
            : new PrintedDocument(renderer.Pdf(layout, data), PrintedDocument.Pdf, "preview.pdf");
    }
}
