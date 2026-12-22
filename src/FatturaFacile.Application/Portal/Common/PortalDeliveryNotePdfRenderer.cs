// <copyright file="PortalDeliveryNotePdfRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner.SystemTemplates;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Renders a delivery note PDF using the tenant's default DDT print template or the built-in system DDT template.
/// </summary>
/// <param name="templates">Print template repository.</param>
/// <param name="loader">Print template loader.</param>
/// <param name="data">Print data resolver.</param>
/// <param name="engine">Print render engine.</param>
public sealed class PortalDeliveryNotePdfRenderer(
    IRepository<PrintDocumentTemplate> templates,
    PrintTemplateLoader loader,
    PrintDataResolver data,
    PrintRenderEngine engine)
{
    /// <summary>Renders the delivery note PDF.</summary>
    /// <param name="note">The delivery note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rendered PDF file DTO.</returns>
    public Task<PortalPdfFileDto> RenderAsync(DeliveryNote note, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(note);
        return RenderCoreAsync(note, cancellationToken);
    }

    private static string SanitizeFileName(string raw)
    {
        var chars = raw.Select(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '-' or '_' ? c : '-').ToArray();
        return new string(chars);
    }

    private async Task<PortalPdfFileDto> RenderCoreAsync(DeliveryNote note, CancellationToken cancellationToken)
    {
        var draft = await ResolveDraftAsync(cancellationToken).ConfigureAwait(false);
        var values = await data.ResolveAsync(PrintDocumentTypes.DeliveryNoteDdt, note.Id, language: null, draft.LetterheadProfileId, cancellationToken).ConfigureAwait(false);
        var output = engine.Render(PrintOutputFormats.Pdf, PrintLayoutResolver.Resolve(draft, values));
        var fileName = SanitizeFileName($"ddt-{note.DdtNumber}.pdf");
        return new PortalPdfFileDto(output.Content, "application/pdf", fileName);
    }

    private async Task<PrintTemplateDraft> ResolveDraftAsync(CancellationToken cancellationToken)
    {
        var candidates = await templates.ListAsync(t => t.DocumentType == PrintDocumentTypes.DeliveryNoteDdt && t.IsActive, cancellationToken).ConfigureAwait(false);
        var selected = candidates.FirstOrDefault(t => t.IsDefaultForTenant) ?? candidates.FirstOrDefault();
        if (selected is not null)
        {
            var state = await loader.StateAsync(selected, cancellationToken).ConfigureAwait(false);
            return PrintTemplateDraft.FromTemplate(state);
        }

        var system = DeliveryNoteTemplate.Build();
        using var doc = JsonDocument.Parse(system.LayoutSchemaJson);
        return new PrintTemplateDraft(
            system.Key,
            Description: null,
            system.DocumentType,
            system.PageSize,
            system.CustomWidthMm,
            system.CustomHeightMm,
            system.Orientation,
            LetterheadProfileId: null,
            doc.RootElement.Clone(),
            Css: null,
            IsDefault: true,
            IsActive: true,
            ChangeSummary: null,
            [.. system.Zones]);
    }
}
