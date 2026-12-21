// <copyright file="PortalQuotePdfRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner.SystemTemplates;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Renders a quote PDF using the tenant's default quote print template or the built-in system quote template.
/// </summary>
/// <param name="templates">Print template repository.</param>
/// <param name="loader">Print template loader.</param>
/// <param name="data">Print data resolver.</param>
/// <param name="engine">Print render engine.</param>
public sealed class PortalQuotePdfRenderer(
    IRepository<PrintDocumentTemplate> templates,
    PrintTemplateLoader loader,
    PrintDataResolver data,
    PrintRenderEngine engine)
{
    /// <summary>Renders the quote PDF.</summary>
    /// <param name="quote">The quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rendered PDF file DTO.</returns>
    public Task<PortalPdfFileDto> RenderAsync(Quote quote, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        return RenderCoreAsync(quote, cancellationToken);
    }

    private async Task<PortalPdfFileDto> RenderCoreAsync(Quote quote, CancellationToken cancellationToken)
    {
        var draft = await PortalPrintTemplateSupport.ResolveDraftAsync(
            templates,
            loader,
            PrintDocumentTypes.Quote,
            QuoteTemplate.Build,
            cancellationToken).ConfigureAwait(false);
        var values = await data.ResolveAsync(PrintDocumentTypes.Quote, quote.Id, language: null, draft.LetterheadProfileId, cancellationToken).ConfigureAwait(false);
        var output = engine.Render(PrintOutputFormats.Pdf, PrintLayoutResolver.Resolve(draft, values));
        var fileName = PortalPrintTemplateSupport.SanitizeFileName($"quote-{quote.QuoteNumber}.pdf");
        return new PortalPdfFileDto(output.Content, "application/pdf", fileName);
    }
}
