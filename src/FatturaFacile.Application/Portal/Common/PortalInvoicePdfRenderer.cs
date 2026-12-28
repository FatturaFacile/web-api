// <copyright file="PortalInvoicePdfRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.PrintDesigner.SystemTemplates;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Renders an invoice PDF using the tenant's default invoice print template or the built-in Swiss/Italian system template.
/// </summary>
/// <param name="templates">Print template repository.</param>
/// <param name="loader">Print template loader.</param>
/// <param name="data">Print data resolver.</param>
/// <param name="engine">Print render engine.</param>
public sealed class PortalInvoicePdfRenderer(
    IRepository<PrintDocumentTemplate> templates,
    PrintTemplateLoader loader,
    PrintDataResolver data,
    PrintRenderEngine engine)
{
    /// <summary>Renders the invoice PDF.</summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rendered PDF file DTO.</returns>
    public Task<PortalPdfFileDto> RenderAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return RenderCoreAsync(invoice, language: null, cancellationToken);
    }

    /// <summary>Renders the invoice PDF in a language other than the one of the invoice.</summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="language">The language, for example "it".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rendered PDF file DTO.</returns>
    public Task<PortalPdfFileDto> RenderInLanguageAsync(Invoice invoice, string language, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentException.ThrowIfNullOrWhiteSpace(language);
        return RenderCoreAsync(invoice, language, cancellationToken);
    }

    private async Task<PortalPdfFileDto> RenderCoreAsync(Invoice invoice, string? language, CancellationToken cancellationToken)
    {
        var draft = await PortalPrintTemplateSupport.ResolveDraftAsync(
            templates,
            loader,
            PrintDocumentTypes.Invoice,
            () => string.Equals(invoice.Jurisdiction, Invoice.JurisdictionItaly, StringComparison.Ordinal)
                ? ItalianCourtesyInvoiceTemplate.Build()
                : SwissInvoiceTemplate.Build(),
            cancellationToken).ConfigureAwait(false);
        var values = await data.ResolveAsync(PrintDocumentTypes.Invoice, invoice.Id, language, draft.LetterheadProfileId, cancellationToken).ConfigureAwait(false);
        var output = engine.Render(PrintOutputFormats.Pdf, PrintLayoutResolver.Resolve(draft, values));
        var fileName = PortalPrintTemplateSupport.SanitizeFileName($"invoice-{invoice.InvoiceNumber}.pdf");
        return new PortalPdfFileDto(output.Content, "application/pdf", fileName);
    }
}
