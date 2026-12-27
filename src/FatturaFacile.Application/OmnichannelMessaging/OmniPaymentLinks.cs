// <copyright file="OmniPaymentLinks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Integrations.Payments;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The online payment link of an open invoice: an open one is reused, otherwise one is created.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="links">The payment links.</param>
/// <param name="sender">The request sender.</param>
public sealed class OmniPaymentLinks(IRepository<Invoice> invoices, IRepository<PortalPaymentLink> links, ISender sender)
{
    /// <summary>Whether a record can be paid online.</summary>
    /// <param name="entity">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True for an invoice with an amount left to pay in EUR or CHF.</returns>
    public Task<bool> AvailableAsync(OmniEntity entity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);
        return AvailableCoreAsync(entity, cancellationToken);
    }

    /// <summary>Gets the link of a record.</summary>
    /// <param name="entity">The record.</param>
    /// <param name="publicBase">The public address of the API.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The absolute address, or null when there is none.</returns>
    public Task<string?> LinkAsync(OmniEntity entity, Uri publicBase, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(publicBase);
        return LinkCoreAsync(entity, publicBase, cancellationToken);
    }

    private static string Absolute(Uri publicBase, string url) =>
        url[0] == '/' ? publicBase.AbsoluteUri.TrimEnd('/') + url : url;

    private async Task<bool> AvailableCoreAsync(OmniEntity entity, CancellationToken cancellationToken)
    {
        if (!string.Equals(entity.Type, OmniLinkedEntityTypes.Invoice, StringComparison.Ordinal))
        {
            return false;
        }

        var invoice = await invoices.GetByIdAsync(entity.Id, cancellationToken).ConfigureAwait(false);
        return invoice is { IsProforma: false, IsCreditNote: false, OutstandingAmount: > 0m, Currency.Length: > 0 }
            && (string.Equals(invoice.Currency, "EUR", StringComparison.Ordinal) || string.Equals(invoice.Currency, "CHF", StringComparison.Ordinal));
    }

    private async Task<string?> LinkCoreAsync(OmniEntity entity, Uri publicBase, CancellationToken cancellationToken)
    {
        if (!await AvailableAsync(entity, cancellationToken).ConfigureAwait(false))
        {
            return null;
        }

        var id = entity.Id;
        var open = await links.ListAsync(l => l.InvoiceId == id && l.Status == PortalPaymentLink.OpenStatus, cancellationToken).ConfigureAwait(false);
        var url = open.OrderByDescending(l => l.CreatedAt).FirstOrDefault()?.Url;
        if (string.IsNullOrEmpty(url))
        {
            try
            {
                var command = new CreatePaymentLinkCommand(id, PaymentMethod: null) { PublicBaseUrl = publicBase.AbsoluteUri.TrimEnd('/') };
                url = (await sender.Send(command, cancellationToken).ConfigureAwait(false)).Url;
            }
            catch (Exception exception) when (exception is RequestValidationException or DomainException)
            {
                return null;
            }
        }

        return string.IsNullOrEmpty(url) ? null : Absolute(publicBase, url);
    }
}
