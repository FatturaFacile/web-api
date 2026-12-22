// <copyright file="GetPortalInvoiceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Handles <see cref="GetPortalInvoiceQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="invoiceItems">The invoice line repository.</param>
public sealed class GetPortalInvoiceQueryHandler(
    PortalTokenService tokenService,
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems)
    : IRequestHandler<GetPortalInvoiceQuery, PortalInvoiceDto>
{
    /// <inheritdoc/>
    public Task<PortalInvoiceDto> Handle(GetPortalInvoiceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalInvoiceDto> HandleCoreAsync(GetPortalInvoiceQuery request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);
        var invoice = await invoices.GetByIdAsync(request.InvoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is null || invoice.ContactId != session.ContactId)
        {
            throw PortalErrors.ResourceNotFound("Invoice not found.");
        }

        var items = await invoiceItems.ListAsync(item => item.InvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<PortalInvoiceItemDto> itemDtos =
        [
            .. items.OrderBy(x => x.Position).Select(x => new PortalInvoiceItemDto(
                x.Id,
                x.Description,
                x.Quantity,
                x.UnitPrice,
                x.TaxRate,
                x.LineTotal)),
        ];

        return new PortalInvoiceDto(
            invoice.Id,
            invoice.InvoiceNumber,
            invoice.Date,
            invoice.DueDate,
            invoice.Currency,
            invoice.TotalNet,
            invoice.TotalTax,
            invoice.TotalGross,
            invoice.TotalPaid,
            invoice.PaymentStatus,
            string.Equals(invoice.PaymentStatus, InvoiceStatuses.Paid, StringComparison.Ordinal),
            invoice.Notes,
            itemDtos);
    }
}
