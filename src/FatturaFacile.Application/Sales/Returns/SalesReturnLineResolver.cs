// <copyright file="SalesReturnLineResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Resolves the lines of a return request against the delivery note or the invoice the goods came with (Laravel
/// "SalesReturnService::resolveLines"): the price of a line is the price it was sold at and its quantity can be returned up
/// to what the source line carries, less what other open or completed returns already took back.
/// </summary>
/// <param name="noteItems">The delivery note line repository.</param>
/// <param name="orderItems">The order line repository.</param>
/// <param name="invoiceItems">The invoice line repository.</param>
/// <param name="returnItems">The return line repository.</param>
/// <param name="returns">The return repository.</param>
/// <param name="executor">The query executor.</param>
public sealed class SalesReturnLineResolver(
    IRepository<DeliveryNoteItem> noteItems,
    IRepository<SalesOrderItem> orderItems,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<SalesReturnItem> returnItems,
    IRepository<SalesReturn> returns,
    IQueryExecutor executor)
{
    private const int QuantityDecimals = 4;
    private const string NotOfSource = "This line does not belong to the source document of the return.";

    /// <summary>
    /// Resolves the lines of a request.
    /// </summary>
    /// <param name="inputs">The validated lines.</param>
    /// <param name="note">The delivery note of the return, when any.</param>
    /// <param name="invoice">The invoice of the return, when any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolved lines, in the order of the request.</returns>
    /// <exception cref="RequestValidationException">A line is not of the source document or goes beyond what can be returned.</exception>
    public Task<IReadOnlyList<ResolvedReturnLine>> ResolveAsync(
        IReadOnlyList<SalesReturnLineInput> inputs,
        DeliveryNote? note,
        Invoice? invoice,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        return ResolveCoreAsync(inputs, note, invoice, cancellationToken);
    }

    private static string Key(int index, string field) => "items." + index.ToString(CultureInfo.InvariantCulture) + "." + field;

    private async Task<IReadOnlyList<ResolvedReturnLine>> ResolveCoreAsync(
        IReadOnlyList<SalesReturnLineInput> inputs,
        DeliveryNote? note,
        Invoice? invoice,
        CancellationToken cancellationToken)
    {
        var lines = new List<ResolvedReturnLine>(inputs.Count);
        var requested = new Dictionary<(bool FromNote, Guid Id), decimal>();
        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            var amount = Math.Round(input.Quantity!.Value, QuantityDecimals, MidpointRounding.AwayFromZero);
            var condition = input.Condition ?? SalesReturnConditions.Resellable;
            var restock = input.Restock ?? true;
            var line = input.DeliveryNoteItemId is { } noteItemId
                ? await FromNoteAsync(note, noteItemId, index, requested, amount, cancellationToken).ConfigureAwait(false)
                : await FromInvoiceAsync(invoice, input.InvoiceItemId, index, requested, amount, cancellationToken).ConfigureAwait(false);
            lines.Add(line with { Condition = condition, Restock = restock });
        }

        return lines;
    }

    private async Task<ResolvedReturnLine> FromNoteAsync(
        DeliveryNote? note,
        Guid noteItemId,
        int index,
        Dictionary<(bool FromNote, Guid Id), decimal> requested,
        decimal amount,
        CancellationToken cancellationToken)
    {
        var source = note is null
            ? null
            : (await noteItems.ListAsync(i => i.DeliveryNoteId == note.Id && i.Id == noteItemId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var orderLine = source?.SalesOrderItemId is { } orderItemId
            ? await orderItems.GetByIdAsync(orderItemId, cancellationToken).ConfigureAwait(false)
            : null;
        return source is null
            ? throw RequestValidationException.ForField(Key(index, "delivery_note_item_id"), NotOfSource)
            : await ReturnableAsync(
                requested,
                (true, source.Id),
                amount,
                source.Quantity,
                new ResolvedReturnLine(source.Id, InvoiceItemId: null, source.SalesOrderItemId, source.ProductId, source.Description, amount, source.UnitPrice, source.TaxRate, orderLine?.DiscountPercentage ?? 0m, string.Empty, Restock: true),
                cancellationToken).ConfigureAwait(false);
    }

    private async Task<ResolvedReturnLine> FromInvoiceAsync(
        Invoice? invoice,
        Guid? invoiceItemId,
        int index,
        Dictionary<(bool FromNote, Guid Id), decimal> requested,
        decimal amount,
        CancellationToken cancellationToken)
    {
        var source = invoice is null || invoiceItemId is null
            ? null
            : (await invoiceItems.ListAsync(i => i.InvoiceId == invoice.Id && i.Id == invoiceItemId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return source is null
            ? throw RequestValidationException.ForField(Key(index, "invoice_item_id"), NotOfSource)
            : await ReturnableAsync(
                requested,
                (false, source.Id),
                amount,
                source.Quantity,
                new ResolvedReturnLine(source.DeliveryNoteItemId, source.Id, source.SalesOrderItemId, source.ProductId, source.Description, amount, source.UnitPrice, source.TaxRate, source.DiscountPercentage, string.Empty, Restock: true),
                cancellationToken).ConfigureAwait(false);
    }

    private async Task<ResolvedReturnLine> ReturnableAsync(
        Dictionary<(bool FromNote, Guid Id), decimal> requested,
        (bool FromNote, Guid Id) source,
        decimal amount,
        decimal sourceQuantity,
        ResolvedReturnLine line,
        CancellationToken cancellationToken)
    {
        requested[source] = requested.GetValueOrDefault(source) + amount;
        var sourceId = source.Id;
        var lines = source.FromNote
            ? returnItems.Query().Where(i => i.DeliveryNoteItemId == sourceId)
            : returnItems.Query().Where(i => i.InvoiceItemId == sourceId);
        var taken = await executor.ToListAsync(
            from item in lines
            join salesReturn in returns.Query() on item.SalesReturnId equals salesReturn.Id
            where SalesReturnStatus.Active.Contains(salesReturn.Status)
            select item.Quantity,
            cancellationToken).ConfigureAwait(false);
        return amount <= 0 || taken.Sum() + requested[source] > sourceQuantity
            ? throw RequestValidationException.ForField("items", $"The quantity of '{line.Description}' exceeds what can still be returned.")
            : line;
    }
}
