// <copyright file="PrintItalianTranslationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Handles <see cref="PrintItalianTranslationQuery"/>.</summary>
/// <param name="access">The caller.</param>
/// <param name="tenants">The companies.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="renderer">The invoice printer.</param>
public sealed class PrintItalianTranslationQueryHandler(LocalizationAccess access, IRepository<Tenant> tenants, IRepository<Invoice> invoices, PortalInvoicePdfRenderer renderer) : IRequestHandler<PrintItalianTranslationQuery, PortalPdfFileDto>
{
    /// <inheritdoc/>
    public Task<PortalPdfFileDto> Handle(PrintItalianTranslationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalPdfFileDto> HandleCoreAsync(PrintItalianTranslationQuery request, CancellationToken cancellationToken)
    {
        var id = request.Id;
        var found = await invoices.ListAsync(i => i.Id == id, cancellationToken).ConfigureAwait(false);
        var invoice = found.Count > 0 ? found[0] : throw EntityNotFoundException.For("Invoice", id);
        var tenant = await tenants.GetByIdAsync(access.GetTenantId(), cancellationToken).ConfigureAwait(false);
        if (!string.Equals(tenant?.Country, "IT", StringComparison.OrdinalIgnoreCase)
            || string.Equals(invoice.Status, InvoiceStatuses.Draft, StringComparison.Ordinal)
            || invoice.Locale?.StartsWith("it", StringComparison.OrdinalIgnoreCase) != false)
        {
            throw new BusinessRuleViolationException("translation_print_unavailable", "Only an issued invoice of an Italian company in another language has an Italian translation.");
        }

        var file = await renderer.RenderInLanguageAsync(invoice, "it", cancellationToken).ConfigureAwait(false);
        return file with { FileName = "IT-" + file.FileName };
    }
}
