// <copyright file="ExportCustomPrintTemplateQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>Handles <see cref="ExportCustomPrintTemplateQuery"/>.</summary>
/// <param name="templates">The templates.</param>
/// <param name="layouts">The layouts.</param>
/// <param name="clock">The clock.</param>
public sealed class ExportCustomPrintTemplateQueryHandler(
    CustomPrintTemplates templates,
    CustomFieldLayouts layouts,
    IDateTimeProvider clock) : IRequestHandler<ExportCustomPrintTemplateQuery, PrintExportFile>
{
    /// <inheritdoc/>
    public Task<PrintExportFile> Handle(ExportCustomPrintTemplateQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PrintExportFile> HandleCoreAsync(ExportCustomPrintTemplateQuery request, CancellationToken cancellationToken)
    {
        var template = await templates.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var layout = PrintTemplateLayout.Of(template);
        var bindings = new List<Dictionary<string, object?>>();
        foreach (var (entity, key) in PrintTemplatePortability.Fields(layout.Blocks, template.DocumentType))
        {
            var definition = (await layouts.ActiveAsync(entity, cancellationToken).ConfigureAwait(false))
                .FirstOrDefault(d => string.Equals(d.Key, key, StringComparison.Ordinal));
            bindings.Add(new(StringComparer.Ordinal) { ["scope"] = entity, ["key"] = key, ["label"] = definition?.Label, ["type"] = definition?.Type });
        }

        var envelope = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["format"] = PrintTemplatePortability.Format,
            ["schema_version"] = PrintTemplatePortability.SchemaVersion,
            ["exported_at"] = clock.UtcNow,
            ["template"] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["document_type"] = template.DocumentType,
                ["code"] = template.Code,
                ["name"] = template.Name,
                ["description"] = template.Description,
                ["language"] = template.Language,
                ["brand"] = template.Brand,
                ["product_line"] = template.ProductLine,
                ["page_format"] = template.PageFormat,
                ["orientation"] = template.Orientation,
                ["margins"] = layout.Margins,
                ["fonts"] = layout.Fonts,
                ["palette"] = layout.Palette,
                ["blocks"] = layout.Blocks,
                ["custom_css"] = template.CustomCss,
            },
            ["custom_field_bindings"] = bindings,
        };
        return new PrintExportFile(JsonSerializer.SerializeToElement(envelope), "print-template-" + template.Code + ".json");
    }
}
