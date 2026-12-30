// <copyright file="CustomPrintRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Renders a template with the data of a document as HTML or PDF.</summary>
/// <param name="engine">The renderers of the print designer.</param>
public sealed class CustomPrintRenderer(PrintRenderEngine engine)
{
    /// <summary>Renders the HTML page.</summary>
    /// <param name="layout">The template.</param>
    /// <param name="data">The document.</param>
    /// <returns>The HTML.</returns>
    public static string Html(PrintTemplateLayout layout, PrintDocumentData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var writer = new PrintHtmlWriter();
        PrintBlockRenderer.Render(layout, data, writer);
        return writer.Page(layout, data.Language, CustomFieldScalars.Text(PrintTemplateEngine.Lookup("document.number", data.Variables)));
    }

    /// <summary>Renders the PDF file.</summary>
    /// <param name="layout">The template.</param>
    /// <param name="data">The document.</param>
    /// <returns>The file.</returns>
    public ReadOnlyMemory<byte> Pdf(PrintTemplateLayout layout, PrintDocumentData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var writer = new PrintPdfWriter(layout);
        PrintBlockRenderer.Render(layout, data, writer);
        return engine.Render(PrintOutputFormats.Pdf, writer.Build(data.Language)).Content;
    }
}
