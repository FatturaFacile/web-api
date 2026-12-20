// <copyright file="ListPagoPaDebtPositionsByInvoiceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Handles <see cref="ListPagoPaDebtPositionsByInvoiceQuery"/>.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="positions">The debt positions.</param>
/// <param name="reader">The reader.</param>
public sealed class ListPagoPaDebtPositionsByInvoiceQueryHandler(IRepository<Invoice> invoices, IRepository<PagoPaDebtPosition> positions, PagoPaDebtPositionReader reader)
    : IRequestHandler<ListPagoPaDebtPositionsByInvoiceQuery, IReadOnlyList<PagoPaDebtPositionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PagoPaDebtPositionDto>> Handle(ListPagoPaDebtPositionsByInvoiceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PagoPaDebtPositionDto>> HandleCoreAsync(ListPagoPaDebtPositionsByInvoiceQuery request, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(request.InvoiceId, cancellationToken).ConfigureAwait(false);
        if (invoice is not { IsDeleted: false })
        {
            throw EntityNotFoundException.For(nameof(Invoice), request.InvoiceId);
        }

        var invoiceId = invoice.Id;
        var rows = await positions.ListAsync(p => p.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false);
        var ordered = rows.OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id).ToList();
        var presented = await reader.PresentAsync(ordered, withDetails: true, cancellationToken).ConfigureAwait(false);
        return [.. ordered.Select(p => presented[p.Id])];
    }
}
