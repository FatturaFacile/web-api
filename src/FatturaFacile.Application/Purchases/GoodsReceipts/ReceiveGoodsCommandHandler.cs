// <copyright file="ReceiveGoodsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Budgeting.SpendControl;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Purchases.Orders;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Purchases.GoodsReceipts;

/// <summary>
/// Handles <see cref="ReceiveGoodsCommand"/> (Laravel "ReceiveGoods::execute"): a partial receipt is allowed, a quantity above
/// the open quantity of a line is refused, and the order becomes received or partially received. Tracked products are not
/// loaded into stock: the inventory module is not ported.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="orderLines">The order line repository.</param>
/// <param name="receipts">The receipt repository.</param>
/// <param name="receiptLines">The receipt line repository.</param>
/// <param name="sequence">The document number series.</param>
/// <param name="calendar">The company calendar.</param>
/// <param name="events">The document timeline.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="academy">The Academy ERP event publisher.</param>
/// <param name="stock">The stock booking.</param>
/// <param name="budgetControl">The spend lock and commitment sync.</param>
public sealed class ReceiveGoodsCommandHandler(
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderItem> orderLines,
    IRepository<GoodsReceipt> receipts,
    IRepository<GoodsReceiptItem> receiptLines,
    IDocumentSequence sequence,
    ITenantCalendar calendar,
    IDocumentEventRecorder events,
    ITenantProvider tenants,
    GoodsReceiptAssembler assembler,
    IUnitOfWork unitOfWork,
    IAcademyErpEventPublisher academy,
    PurchaseOrderStockBooker stock,
    IPurchaseBudgetControl budgetControl)
    : IRequestHandler<ReceiveGoodsCommand, GoodsReceiptDto>
{
    private const int QuantityDecimals = 4;

    /// <inheritdoc/>
    public Task<GoodsReceiptDto> Handle(ReceiveGoodsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Round(decimal quantity) => Math.Round(quantity, QuantityDecimals, MidpointRounding.AwayFromZero);

    private static Dictionary<Guid, decimal> ParseLines(IReadOnlyDictionary<string, decimal>? lines)
    {
        var parsed = new Dictionary<Guid, decimal>();
        foreach (var (key, quantity) in lines ?? new Dictionary<string, decimal>(StringComparer.Ordinal))
        {
            if (Guid.TryParse(key, CultureInfo.InvariantCulture, out var id))
            {
                parsed[id] = quantity;
            }
        }

        return parsed;
    }

    private static List<(PurchaseOrderItem Line, decimal Quantity)> SelectLines(IReadOnlyList<PurchaseOrderItem> stored, IReadOnlyDictionary<string, decimal>? requestedLines)
    {
        var everyOpenQuantity = requestedLines is null || requestedLines.Count == 0;
        var requested = ParseLines(requestedLines);
        var selected = new List<(PurchaseOrderItem, decimal)>();
        foreach (var line in stored.OrderBy(i => i.Position).ThenBy(i => i.Id))
        {
            var open = Round(line.OpenQuantity);
            var quantity = everyOpenQuantity ? open : Round(requested.GetValueOrDefault(line.Id));
            if (quantity <= 0)
            {
                continue;
            }

            if (quantity > open)
            {
                throw RequestValidationException.ForField("lines", $"The quantity for \"{line.Description}\" exceeds the open quantity.");
            }

            selected.Add((line, quantity));
        }

        return selected.Count == 0
            ? throw RequestValidationException.ForField("lines", "There is nothing left to receive.")
            : selected;
    }

    private async Task<GoodsReceiptDto> HandleCoreAsync(ReceiveGoodsCommand command, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(command.OrderId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PurchaseOrder), command.OrderId);
        PurchaseOrderRules.AssertReceivable(order);

        var stored = await orderLines.ListAsync(i => i.PurchaseOrderId == order.Id, cancellationToken).ConfigureAwait(false);
        var toReceive = SelectLines(stored, command.Lines);
        await stock.AssertReceivableAsync([.. toReceive.Select(l => l.Line.ProductId).OfType<Guid>()], cancellationToken).ConfigureAwait(false);

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var date = command.Date ?? today;
        var number = await sequence.NextAsync(DocumentTypes.GoodsReceipt, today.Year, cancellationToken).ConfigureAwait(false);
        var receipt = new GoodsReceipt(order.SupplierId, number.Number, date);
        receipt.SetPurchaseOrder(order.Id);
        receipt.SetNotes(command.Notes);
        await receipts.AddAsync(receipt, cancellationToken).ConfigureAwait(false);

        var tenant = order.TenantId ?? tenants.TenantId;
        foreach (var (line, quantity) in toReceive)
        {
            var item = new GoodsReceiptItem(receipt.Id, line.Description, quantity, line.UnitPrice);
            item.AssignTenant(tenant);
            item.SetSource(line.Id, line.ProductId);
            await receiptLines.AddAsync(item, cancellationToken).ConfigureAwait(false);
            line.Receive(quantity);
            orderLines.Update(line);
        }

        await stock.ReceiveAsync(receipt, toReceive, cancellationToken).ConfigureAwait(false);
        order.RecordReceipt(stored);
        await events.RecordAsync(
            DocumentTypes.PurchaseOrder,
            order.Id,
            "goods_received",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["goods_receipt_id"] = receipt.Id },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await budgetControl.SyncAsync(order, cancellationToken).ConfigureAwait(false);
        await academy.PublishAsync(
            AcademyErpEvents.GoodsReceived,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["goods_receipt_id"] = receipt.Id, ["purchase_order_id"] = order.Id },
            cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(receipt, cancellationToken).ConfigureAwait(false);
    }
}
