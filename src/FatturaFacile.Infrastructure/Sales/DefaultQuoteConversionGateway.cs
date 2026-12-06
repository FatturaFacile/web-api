// <copyright file="DefaultQuoteConversionGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Infrastructure.Sales;

/// <summary>
/// Default <see cref="IQuoteConversionGateway"/>: a quote becomes a real, confirmed sales order, a real, issued delivery
/// note or a real, issued invoice. Register another gateway before the infrastructure registration to replace it.
/// </summary>
/// <param name="orders">The quote to sales order converter.</param>
/// <param name="notes">The quote to delivery note converter.</param>
/// <param name="invoices">The quote to invoice converter.</param>
public sealed class DefaultQuoteConversionGateway(QuoteToSalesOrderConverter orders, QuoteToDeliveryNoteConverter notes, QuoteToInvoiceConverter invoices) : IQuoteConversionGateway
{
    /// <inheritdoc/>
    public Task<QuoteConversionOutcome> ConvertToOrderAsync(Quote quote, IReadOnlyList<QuoteItem> items, CancellationToken cancellationToken) =>
        orders.ConvertAsync(quote, items, cancellationToken);

    /// <inheritdoc/>
    public Task<QuoteConversionOutcome> CreateDeliveryNoteAsync(Quote quote, IReadOnlyList<QuoteItem> items, QuoteDeliveryNoteRequest transport, CancellationToken cancellationToken) =>
        notes.ConvertAsync(quote, items, transport, cancellationToken);

    /// <inheritdoc/>
    public Task<QuoteConversionOutcome> CreateInvoiceAsync(Quote quote, IReadOnlyList<QuoteItem> items, CancellationToken cancellationToken) =>
        invoices.ConvertAsync(quote, items, cancellationToken);
}
