// <copyright file="ReturnEligibilityEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Evaluates a return against the invoice or the delivery note it comes from (Laravel "ReturnEligibilityService::evaluate"): the
/// age of the sale against the return and warranty windows, the price of every line, the restocking fee and the refund.
/// </summary>
/// <param name="settings">The settings of the returns.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="invoiceItems">The invoice lines.</param>
/// <param name="deliveryNotes">The delivery notes.</param>
/// <param name="deliveryNoteItems">The delivery note lines.</param>
/// <param name="products">The products.</param>
/// <param name="reasons">The reason codes.</param>
/// <param name="calendar">The calendar of the company.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The evaluator reads the settings, the source documents, the products and the reasons.")]
public sealed class ReturnEligibilityEvaluator(
    ReturnsSettingsProvider settings,
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<DeliveryNote> deliveryNotes,
    IRepository<DeliveryNoteItem> deliveryNoteItems,
    IRepository<CatalogProduct> products,
    IRepository<ReturnReasonCode> reasons,
    ITenantCalendar calendar)
{
    private const string DefaultDescription = "Item";

    private const decimal DefaultTaxRate = 22m;

    /// <summary>
    /// Evaluates the return.
    /// </summary>
    /// <param name="request">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The eligibility, the fee, the refund and the priced lines.</returns>
    public Task<ReturnEligibilityDto> EvaluateAsync(ReturnEvaluationRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return EvaluateCoreAsync(request, cancellationToken);
    }

    private static int WindowOrDefault(int days, int fallback) => days > 0 ? days : fallback;

    private async Task<ReturnEligibilityDto> EvaluateCoreAsync(ReturnEvaluationRequest request, CancellationToken cancellationToken)
    {
        var setting = await settings.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var requestedOn = request.RequestedOn ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var invoice = request.InvoiceId is { } invoiceId ? await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) : null;
        var deliveryNote = request.DeliveryNoteId is { } noteId ? await deliveryNotes.GetByIdAsync(noteId, cancellationToken).ConfigureAwait(false) : null;
        if (invoice is null && deliveryNote is null)
        {
            throw ReturnsErrors.NoSource();
        }

        if (invoice is not null && (invoice.ContactId != request.ContactId || invoice.IsCreditNote || invoice.IsProforma))
        {
            throw ReturnsErrors.InvoiceUnknown();
        }

        if (deliveryNote is not null && deliveryNote.ContactId != request.ContactId)
        {
            throw ReturnsErrors.DeliveryNoteUnknown();
        }

        var sourceDate = invoice?.Date ?? deliveryNote!.Date;
        var days = ReturnEligibilityCalculator.DaysSince(sourceDate, requestedOn);
        var returnWindow = WindowOrDefault(setting.ReturnWindowDays, ReturnsSetting.DefaultWindowDays);
        var warrantyWindow = WindowOrDefault(setting.WarrantyWindowDays, ReturnsSetting.DefaultWarrantyWindowDays);
        var withinReturn = days <= returnWindow;
        var withinWarranty = days <= warrantyWindow;

        var reason = (await reasons.ListAsync(r => r.Code == request.ReasonCode, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var isDefect = reason?.IsDefect ?? ReturnEligibilityCalculator.DefectReasonCodes.Contains(request.ReasonCode, StringComparer.Ordinal);

        var lines = await PriceLinesAsync(request.Lines, invoice, deliveryNote, cancellationToken).ConfigureAwait(false);
        var gross = ReturnEligibilityCalculator.Cents(lines.Sum(l => l.LineTotal));
        var (feeApplicable, feePercent, feeAmount, feeNet) = ReturnEligibilityCalculator.Fee(gross, ReturnEligibilityCalculator.IsZeroFee(request.ReasonCode, isDefect), request.RestockingFeePercent ?? setting.DefaultRestockingFeePercent);
        return new ReturnEligibilityDto(
            isDefect ? withinWarranty : withinReturn,
            withinReturn,
            withinWarranty,
            returnWindow,
            warrantyWindow,
            days,
            sourceDate,
            isDefect,
            feeApplicable,
            feePercent,
            feeAmount,
            gross,
            feeNet,
            lines);
    }

    private async Task<IReadOnlyList<ReturnEligibilityLineDto>> PriceLinesAsync(IReadOnlyList<ReturnLineRequest> lines, Invoice? invoice, DeliveryNote? deliveryNote, CancellationToken cancellationToken)
    {
        var result = new List<ReturnEligibilityLineDto>(lines.Count);
        for (var index = 0; index < lines.Count; index++)
        {
            var line = lines[index];
            var quantity = ReturnEligibilityCalculator.Fourth(line.Quantity);
            var priced = line switch
            {
                { InvoiceItemId: { } itemId } when invoice is not null => await FromInvoiceAsync(index, itemId, invoice, cancellationToken).ConfigureAwait(false),
                { DeliveryNoteItemId: { } itemId } when deliveryNote is not null => await FromDeliveryNoteAsync(index, itemId, deliveryNote, cancellationToken).ConfigureAwait(false),
                { ProductId: { } productId } => await FromProductAsync(line, productId, cancellationToken).ConfigureAwait(false),
                _ => new Priced(line.ProductId, line.Description ?? DefaultDescription, 0m, DefaultTaxRate),
            };
            var total = ReturnEligibilityCalculator.Cents(quantity * priced.UnitPrice);
            result.Add(new ReturnEligibilityLineDto(index, priced.ProductId, priced.Description, quantity, priced.UnitPrice, priced.TaxRate, total));
        }

        return result;
    }

    private async Task<Priced> FromInvoiceAsync(int index, Guid itemId, Invoice invoice, CancellationToken cancellationToken)
    {
        var item = (await invoiceItems.ListAsync(i => i.Id == itemId && i.InvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw ReturnsErrors.LineOutsideSource(index, "invoice_item_id");
        var price = ReturnEligibilityCalculator.Fourth(item.UnitPrice * (1m - (item.DiscountPercentage / 100m)));
        return new Priced(item.ProductId, item.Description, price, ReturnEligibilityCalculator.Cents(item.TaxRate));
    }

    private async Task<Priced> FromDeliveryNoteAsync(int index, Guid itemId, DeliveryNote deliveryNote, CancellationToken cancellationToken)
    {
        var item = (await deliveryNoteItems.ListAsync(i => i.Id == itemId && i.DeliveryNoteId == deliveryNote.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw ReturnsErrors.LineOutsideSource(index, "delivery_note_item_id");
        return new Priced(item.ProductId, item.Description, ReturnEligibilityCalculator.Fourth(item.UnitPrice), ReturnEligibilityCalculator.Cents(item.TaxRate));
    }

    private async Task<Priced> FromProductAsync(ReturnLineRequest line, Guid productId, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(productId, cancellationToken).ConfigureAwait(false);
        return product is null
            ? new Priced(productId, line.Description ?? DefaultDescription, 0m, DefaultTaxRate)
            : new Priced(productId, product.Name, ReturnEligibilityCalculator.Fourth(product.SalePrice), ReturnEligibilityCalculator.Cents(product.TaxRate));
    }

    private readonly record struct Priced(Guid? ProductId, string Description, decimal UnitPrice, decimal TaxRate);
}
