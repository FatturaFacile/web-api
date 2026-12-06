// <copyright file="GrIrClosingLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// An order line accrued by a GR/IR closing (table "grir_closing_lines"): what was received, returned and invoiced at the
/// period end and the open amount.
/// </summary>
/// <param name="runId">The closing the line belongs to.</param>
/// <param name="purchaseOrderId">The purchase order.</param>
/// <param name="purchaseOrderLineId">The purchase order line.</param>
public sealed class GrIrClosingLine(Guid runId, Guid purchaseOrderId, Guid purchaseOrderLineId)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the closing the line belongs to.
    /// </summary>
    public Guid RunId { get; } = runId;

    /// <summary>
    /// Gets the purchase order.
    /// </summary>
    public Guid PurchaseOrderId { get; } = purchaseOrderId;

    /// <summary>
    /// Gets the purchase order line.
    /// </summary>
    public Guid PurchaseOrderLineId { get; } = purchaseOrderLineId;

    /// <summary>
    /// Gets the supplier of the order.
    /// </summary>
    public Guid? SupplierId { get; private set; }

    /// <summary>
    /// Gets the currency of the order.
    /// </summary>
    public string? Currency { get; private set; }

    /// <summary>
    /// Gets the exchange rate of the order to the accounting currency.
    /// </summary>
    public decimal ExchangeRate { get; private set; } = 1m;

    /// <summary>
    /// Gets the ordered quantity.
    /// </summary>
    public decimal OrderedQuantity { get; private set; }

    /// <summary>
    /// Gets the quantity received up to the period end.
    /// </summary>
    public decimal ReceivedQuantity { get; private set; }

    /// <summary>
    /// Gets the quantity sent back to the supplier.
    /// </summary>
    public decimal ReturnedQuantity { get; private set; }

    /// <summary>
    /// Gets the quantity invoiced.
    /// </summary>
    public decimal InvoicedQuantity { get; private set; }

    /// <summary>
    /// Gets the quantity received and not invoiced.
    /// </summary>
    public decimal OpenQuantity { get; private set; }

    /// <summary>
    /// Gets the quantity invoiced beyond the goods received.
    /// </summary>
    public decimal OverInvoicedQuantity { get; private set; }

    /// <summary>
    /// Gets the unit price of the order line.
    /// </summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>
    /// Gets the accrued amount in the currency of the order.
    /// </summary>
    public decimal Amount { get; private set; }

    /// <summary>
    /// Gets the accrued amount in the accounting currency.
    /// </summary>
    public decimal AmountBase { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the figures of the line.
    /// </summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="currency">The currency of the order.</param>
    /// <param name="exchangeRate">The exchange rate.</param>
    /// <param name="quantities">The ordered, received, returned, invoiced, open and over-invoiced quantities.</param>
    /// <param name="unitPrice">The unit price.</param>
    /// <param name="amount">The amount in the order currency.</param>
    /// <param name="amountBase">The amount in the accounting currency.</param>
    public void Record(Guid? supplierId, string? currency, decimal exchangeRate, (decimal Ordered, decimal Received, decimal Returned, decimal Invoiced, decimal Open, decimal Over) quantities, decimal unitPrice, decimal amount, decimal amountBase)
    {
        SupplierId = supplierId;
        Currency = currency;
        ExchangeRate = exchangeRate;
        OrderedQuantity = quantities.Ordered;
        ReceivedQuantity = quantities.Received;
        ReturnedQuantity = quantities.Returned;
        InvoicedQuantity = quantities.Invoiced;
        OpenQuantity = quantities.Open;
        OverInvoicedQuantity = quantities.Over;
        UnitPrice = unitPrice;
        Amount = amount;
        AmountBase = amountBase;
    }
}
