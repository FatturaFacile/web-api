// <copyright file="QuoteToSalesOrderConverter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Converts an accepted or acceptable quote into a confirmed sales order (Laravel "ConvertQuoteToOrder" and
/// "SalesQuoteService::convertToOrder"): the order is numbered on the order series, dated today on the calendar of the
/// company and due in 30 days, priced from every line of the quote, then confirmed; the quote ends accepted and points
/// at the order.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="registrar">The service that numbers and registers a new order.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="events">The document timeline.</param>
/// <param name="transitions">The confirmation and cancellation service.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class QuoteToSalesOrderConverter(
    IRepository<SalesOrder> orders,
    SalesOrderRegistrar registrar,
    ITenantCalendar calendar,
    IDocumentEventRecorder events,
    SalesOrderTransitions transitions,
    SalesOrderAssembler assembler,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// The number of days between the order date and its due date.
    /// </summary>
    public const int DueDays = 30;

    private const string QuoteField = "quote";

    /// <summary>
    /// Creates the order of a quote; the quote must already have passed the conversion guard.
    /// </summary>
    /// <param name="quote">The tracked quote.</param>
    /// <param name="items">The lines of the quote.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created order.</returns>
    /// <exception cref="RequestValidationException">The quote was already converted (error on "quote").</exception>
    public Task<QuoteConversionOutcome> ConvertAsync(Quote quote, IReadOnlyList<QuoteItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(quote);
        ArgumentNullException.ThrowIfNull(items);
        return ConvertCoreAsync(quote, items, cancellationToken);
    }

    private static SalesOrderLineInput ToInput(QuoteItem item) =>
        new(
            item.ProductId,
            item.Description,
            item.Quantity,
            item.UnitPrice,
            item.TaxRate,
            item.DiscountPercentage,
            item.CostPrice,
            item.Uom,
            item.Notes);

    private async Task<QuoteConversionOutcome> ConvertCoreAsync(Quote quote, IReadOnlyList<QuoteItem> items, CancellationToken cancellationToken)
    {
        if (quote.ConvertedToOrderId is not null || await orders.AnyAsync(o => o.QuoteId == quote.Id, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField(QuoteField, "This quote has already been converted to an order.");
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var order = await registrar.RegisterAsync(
            quote.ContactId,
            today,
            quote.Currency,
            created =>
            {
                created.LinkQuote(quote.Id);
                created.SetDueDate(today.AddDays(DueDays));
                created.SetCommercialTerms(quote.PriceListId, quote.DiscountPolicyId, quote.PaymentTerms, quote.ShippingTerms);
                created.SetNotes($"Converted from Quote {quote.QuoteNumber}");
            },
            [.. items.Select(ToInput)],
            cancellationToken).ConfigureAwait(false);
        await transitions.ConfirmAsync(order, cancellationToken).ConfigureAwait(false);

        quote.MarkConvertedToOrder(order.Id);
        await events.RecordAsync(
            DocumentTypes.Quote,
            quote.Id,
            "converted_to_order",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["sales_order_id"] = order.Id },
            cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var document = await assembler.AssembleAsync(order, cancellationToken).ConfigureAwait(false);
        return new QuoteConversionOutcome(order.Id, SalesOrderJson.ToElement(document));
    }
}
