// <copyright file="ConvertCpqQuoteToSalesOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Quoting.Conversion;

/// <summary>
/// Handles <see cref="ConvertCpqQuoteToSalesOrderCommand"/> (Laravel "ConvertQuoteToSalesOrderHandler"): only an accepted quote
/// with a customer record and a billable line converts; a quote already converted into an order answers with that order and one
/// converted into an invoice is refused (422).
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="registrar">The sales order registrar.</param>
/// <param name="calendar">The tenant calendar.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="user">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConvertCpqQuoteToSalesOrderCommandHandler(
    IRepository<CpqQuote> quotes,
    IRepository<SalesOrder> orders,
    SalesOrderRegistrar registrar,
    ITenantCalendar calendar,
    QuoteAuditTrail audit,
    ICurrentUserService user,
    IUnitOfWork unitOfWork) : IRequestHandler<ConvertCpqQuoteToSalesOrderCommand, CpqOrderConversionDto>
{
    /// <inheritdoc/>
    public Task<CpqOrderConversionDto> Handle(ConvertCpqQuoteToSalesOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private static SalesOrderLineInput ToInput(CpqBillableLine line) =>
        new(line.ProductId, line.Description, line.Quantity, line.UnitPrice, line.TaxRate, DiscountPercentage: 0m, CostPrice: null, line.Uom);

    private async Task<CpqOrderConversionDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QuotingErrors.Quote();
        if (quote.ConvertedSalesOrderId is { } existingId)
        {
            var existing = await orders.GetByIdAsync(existingId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(SalesOrder), existingId);
            return new CpqOrderConversionDto(existing.Id, existing.OrderNumber);
        }

        if (quote.ConvertedInvoiceId is not null)
        {
            throw QuotingErrors.ConvertedToInvoice(quote.QuoteNumber);
        }

        if (!string.Equals(quote.Status, CpqQuoteStatuses.Accepted, StringComparison.Ordinal))
        {
            throw QuotingErrors.NotAcceptedYet(quote.QuoteNumber, quote.Status);
        }

        var contactId = quote.ContactId ?? throw QuotingErrors.WithoutCustomer();
        var items = QuoteBillableLines.Of(quote);
        if (items.Count == 0)
        {
            throw QuotingErrors.NoBillableLine();
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var order = await registrar.RegisterAsync(
            contactId,
            today,
            quote.Currency,
            created =>
            {
                created.SetCommercialTerms(priceListId: null, discountPolicyId: null, quote.PaymentTerms, shippingMethod: null);
                created.SetNotes($"Converted from quote {quote.QuoteNumber}; signed proposal SHA-256 {quote.SignedDocumentHash}");
            },
            [.. items.Select(ToInput)],
            cancellationToken).ConfigureAwait(false);

        quote.MarkConvertedToOrder(order.Id);
        quotes.Update(quote);
        _ = await audit.RecordAsync(quote, "converted_to_order", user.UserId?.ToString(), ipAddress: null, new Dictionary<string, object?>(StringComparer.Ordinal) { ["sales_order_id"] = order.Id }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CpqOrderConversionDto(order.Id, order.OrderNumber);
    }
}
