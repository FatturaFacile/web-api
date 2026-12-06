// <copyright file="PurchaseOrderPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Maps a purchase order and its lines to the order resource (Laravel "PurchaseOrderResource"): amounts are decimal
/// strings, the order number falls back from the purchase order number to the order number.
/// </summary>
public static class PurchaseOrderPresenter
{
    private static readonly JsonElement EmptyList = JsonElement.Parse("[]");

    /// <summary>
    /// Maps an order.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="supplier">The supplier resource, or <see langword="null"/> when it is not loaded.</param>
    /// <param name="lines">The lines of the order, in line order.</param>
    /// <param name="links">The requisition lines converted into the order.</param>
    /// <param name="receipts">The goods receipts of the order, or <see langword="null"/> for none.</param>
    /// <returns>The resource.</returns>
    public static PurchaseOrderDto Map(PurchaseOrder order, SupplierDto? supplier, IReadOnlyList<PurchaseOrderLineDto> lines, IReadOnlyList<PurchaseOrderSourceLinkDto> links, IReadOnlyList<PurchaseReceiptDto>? receipts = null)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(links);
        return new PurchaseOrderDto(
            order.Id,
            order.PoNumber ?? order.OrderNumber,
            order.SupplierId,
            order.Status,
            order.OrderType,
            order.Date,
            order.ExpectedDeliveryDate,
            order.Currency,
            ProcurementDecimal.Text(order.ExchangeRate, PurchaseOrder.ExchangeRateScale),
            ProcurementDecimal.Text(order.NetAmount),
            ProcurementDecimal.Text(order.TaxAmount),
            ProcurementDecimal.Text(order.TotalAmount),
            order.IsBudgetEncumbered,
            ProcurementDecimal.Text(order.BudgetCommittedAmount),
            order.IsLocked,
            order.SupplierContractId,
            order.PurchaseRequisitionId,
            order.RfqId,
            order.CostCenterId,
            order.ProjectId,
            order.WorkflowInstanceId,
            order.SubmittedAt,
            order.ApprovedAt,
            order.ApprovedBy,
            order.SentAt,
            order.SalesOrderId,
            order.IsDropship,
            order.SourceType,
            order.SourceId,
            order.DispatchChannel,
            order.SupplierConfirmationNumber,
            order.ConfirmedAt,
            order.PromisedDeliveryDate,
            order.ExchangeRateDate,
            order.ExchangeRateSource,
            order.ReminderCount,
            order.LastReminderAt,
            order.PaymentTermsCode,
            order.Incoterms,
            Address(order.ShippingAddress),
            order.Notes,
            supplier,
            lines,
            receipts ?? [],
            links,
            order.CreatedAt,
            order.UpdatedAt);
    }

    /// <summary>
    /// Maps a line.
    /// </summary>
    /// <param name="line">The line.</param>
    /// <returns>The resource.</returns>
    public static PurchaseOrderLineDto MapLine(PurchaseOrderLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new PurchaseOrderLineDto(
            line.Id,
            line.LineNumber,
            line.Description,
            line.SupplierCatalogId,
            line.SupplierContractLineId,
            ProcurementDecimal.Text(line.QuantityOrdered, 4),
            ProcurementDecimal.Text(line.QuantityReceived, 4),
            ProcurementDecimal.Text(line.QuantityReturned, 4),
            ProcurementDecimal.Text(line.QuantityInvoiced, 4),
            line.Uom,
            line.BaseUom,
            ProcurementDecimal.Text(line.UomConversionFactor, 6),
            ProcurementDecimal.Text(line.QuantityBaseOrdered, 4),
            ProcurementDecimal.Text(line.QuantityBaseReceived, 4),
            ProcurementDecimal.Text(line.QuantityConfirmed, 4),
            Cascade(line.DiscountCascade),
            ProcurementDecimal.Text(line.DiscountPercentEffective, 4),
            line.ConfirmedDeliveryDate,
            line.PromisedDeliveryDate,
            line.SalesOrderLineId,
            ProcurementDecimal.Text(line.UnitPrice, 4),
            ProcurementDecimal.Text(line.ListUnitPrice, 4),
            ProcurementDecimal.Text(line.TaxRate),
            ProcurementDecimal.Text(line.LineNetAmount),
            ProcurementDecimal.Text(line.LineTaxAmount),
            ProcurementDecimal.Text(line.LineTotalAmount),
            line.IsClosed);
    }

    /// <summary>
    /// Maps a converted requisition line.
    /// </summary>
    /// <param name="link">The link.</param>
    /// <param name="requisitionNumber">The number of the requisition, or <see langword="null"/> when it is gone.</param>
    /// <returns>The resource.</returns>
    public static PurchaseOrderSourceLinkDto MapLink(RequisitionDocumentLink link, string? requisitionNumber)
    {
        ArgumentNullException.ThrowIfNull(link);
        return new PurchaseOrderSourceLinkDto(
            link.Id,
            link.PurchaseRequisitionId,
            link.PurchaseRequisitionLineId,
            requisitionNumber,
            link.TargetDocumentLineId,
            ProcurementDecimal.Text(link.ConvertedQuantity, 4));
    }

    /// <summary>
    /// Writes the discount steps of a line as the JSON list the line stores.
    /// </summary>
    /// <param name="steps">The normalized steps.</param>
    /// <returns>The JSON list of four-decimal texts, or <see langword="null"/> when there are no steps.</returns>
    public static string? WriteCascade(IReadOnlyList<decimal> steps)
    {
        ArgumentNullException.ThrowIfNull(steps);
        return steps.Count == 0 ? null : JsonSerializer.Serialize(steps.Select(step => ProcurementDecimal.Text(step, 4)));
    }

    private static IReadOnlyList<string>? Cascade(string? stored) =>
        string.IsNullOrWhiteSpace(stored) ? null : JsonSerializer.Deserialize<List<string>>(stored);

    private static JsonElement Address(string stored)
    {
        var node = JsonNode.Parse(stored);
        return node is JsonObject { Count: > 0 } or JsonArray { Count: > 0 } ? JsonSerializer.SerializeToElement(node) : EmptyList;
    }
}
