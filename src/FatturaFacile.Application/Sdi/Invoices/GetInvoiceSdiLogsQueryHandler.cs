// <copyright file="GetInvoiceSdiLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Sdi.Channels;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// Handles <see cref="GetInvoiceSdiLogsQuery"/>.
/// </summary>
/// <param name="invoices">The sales invoices.</param>
/// <param name="outbound">The transmissions.</param>
/// <param name="inbound">The receipts.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetInvoiceSdiLogsQueryHandler(
    IRepository<Invoice> invoices,
    IRepository<SdiOutboundLog> outbound,
    IRepository<SdiInboundLog> inbound,
    IMapper mapper)
    : IRequestHandler<GetInvoiceSdiLogsQuery, InvoiceSdiLogsDto>
{
    /// <inheritdoc />
    public Task<InvoiceSdiLogsDto> Handle(GetInvoiceSdiLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.InvoiceId, cancellationToken);
    }

    private async Task<InvoiceSdiLogsDto> HandleCoreAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        if (!await invoices.AnyAsync(i => i.Id == invoiceId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(Invoice), invoiceId);
        }

        var sent = await outbound.ListAsync(l => l.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false);
        var received = await inbound.ListAsync(l => l.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false);
        return new InvoiceSdiLogsDto(
            [.. sent.OrderByDescending(l => l.CreatedAt).ThenByDescending(l => l.Id).Select(mapper.Map<SdiOutboundLogDto>)],
            [.. received.OrderByDescending(l => l.CreatedAt).ThenByDescending(l => l.Id).Select(mapper.Map<SdiInboundLogDto>)]);
    }
}
