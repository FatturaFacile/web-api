// <copyright file="ListEbillHubTransmissionsByInvoiceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SwissEbill;
using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Handles <see cref="ListEbillHubTransmissionsByInvoiceQuery"/>.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="transmissions">The transmissions.</param>
/// <param name="reader">The reader.</param>
public sealed class ListEbillHubTransmissionsByInvoiceQueryHandler(
    IRepository<Invoice> invoices,
    IRepository<EbillTransmission> transmissions,
    EbillHubTransmissionReader reader)
    : IRequestHandler<ListEbillHubTransmissionsByInvoiceQuery, IReadOnlyList<EbillHubTransmissionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<EbillHubTransmissionDto>> Handle(ListEbillHubTransmissionsByInvoiceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<EbillHubTransmissionDto>> HandleCoreAsync(ListEbillHubTransmissionsByInvoiceQuery request, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(request.InvoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is not { IsDeleted: false })
        {
            throw EntityNotFoundException.For(nameof(Invoice), request.InvoiceId);
        }

        var invoiceId = invoice.Id;
        var rows = await transmissions.ListAsync(t => t.InvoiceId == invoiceId && t.BillerProfileId != null, cancellationToken).ConfigureAwait(false);
        var ordered = rows.OrderByDescending(t => t.CreatedAt).ThenBy(t => t.Id).ToList();
        var presented = await reader.PresentAsync(ordered, withEvents: true, cancellationToken).ConfigureAwait(false);
        return [.. ordered.Select(t => presented[t.Id])];
    }
}
