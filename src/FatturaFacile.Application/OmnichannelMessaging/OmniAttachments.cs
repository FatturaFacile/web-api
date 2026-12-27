// <copyright file="OmniAttachments.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Renders the PDF of an invoice or quote and keeps it for the download address.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="invoicePdf">The invoice renderer.</param>
/// <param name="quotePdf">The quote renderer.</param>
/// <param name="store">The file store.</param>
/// <param name="tenant">The active tenant.</param>
public sealed class OmniAttachments(
    IRepository<Invoice> invoices,
    IRepository<Quote> quotes,
    PortalInvoicePdfRenderer invoicePdf,
    PortalQuotePdfRenderer quotePdf,
    IPortalAttachmentStore store,
    ITenantProvider tenant)
{
    /// <summary>The attachment type of an invoice.</summary>
    public const string InvoicePdf = "InvoiceQrBillPdf";

    /// <summary>The attachment type of a quote.</summary>
    public const string QuotePdf = "QuotePdf";

    /// <summary>Whether a record type has a PDF.</summary>
    /// <param name="type">The record type.</param>
    /// <returns>True for invoices and quotes.</returns>
    public static bool Supports(string type) =>
        string.Equals(type, OmniLinkedEntityTypes.Invoice, StringComparison.Ordinal) || string.Equals(type, OmniLinkedEntityTypes.Quote, StringComparison.Ordinal);

    /// <summary>Renders and stores the PDF of a record.</summary>
    /// <param name="entity">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The storage path and attachment type, or null when the record has no PDF.</returns>
    public Task<(string Path, string Type)?> StoreAsync(OmniEntity entity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return StoreCoreAsync(entity, cancellationToken);
    }

    private async Task<(string Path, string Type)?> StoreCoreAsync(OmniEntity entity, CancellationToken cancellationToken)
    {
        var file = entity.Type switch
        {
            OmniLinkedEntityTypes.Invoice => await invoices.GetByIdAsync(entity.Id, cancellationToken).ConfigureAwait(false) is { } invoice
                ? await invoicePdf.RenderAsync(invoice, cancellationToken).ConfigureAwait(false)
                : null,
            OmniLinkedEntityTypes.Quote => await quotes.GetByIdAsync(entity.Id, cancellationToken).ConfigureAwait(false) is { } quote
                ? await quotePdf.RenderAsync(quote, cancellationToken).ConfigureAwait(false)
                : null,
            _ => null,
        };
        if (file is null)
        {
            return null;
        }

        var path = $"omnichannel/{tenant.TenantId:N}/{Guid.CreateVersion7():N}/{file.FileName}";
        await store.SaveAsync(path, file.Content, cancellationToken).ConfigureAwait(false);
        return (path, string.Equals(entity.Type, OmniLinkedEntityTypes.Invoice, StringComparison.Ordinal) ? InvoicePdf : QuotePdf);
    }
}
