// <copyright file="CorporateIntercompanyVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CorporateGroup;

/// <summary>The keys of the intercompany operations between the companies of a corporate group.</summary>
public static class CorporateIntercompanyVocabulary
{
    /// <summary>A booked operation.</summary>
    public const string StatusPosted = "posted";

    /// <summary>A cancelled operation or document.</summary>
    public const string StatusCancelled = "cancelled";

    /// <summary>An issued document.</summary>
    public const string StatusIssued = "issued";

    /// <summary>The default transaction type.</summary>
    public const string Goods = "goods";

    /// <summary>The side of the selling company.</summary>
    public const string SellerSide = "seller";

    /// <summary>The side of the buying company.</summary>
    public const string BuyerSide = "buyer";

    /// <summary>The sales order of the seller.</summary>
    public const string SalesOrder = "sales_order";

    /// <summary>The sales invoice of the seller.</summary>
    public const string SalesInvoice = "sales_invoice";

    /// <summary>The purchase order of the buyer.</summary>
    public const string PurchaseOrder = "purchase_order";

    /// <summary>The purchase invoice of the buyer.</summary>
    public const string PurchaseInvoice = "purchase_invoice";

    /// <summary>The series of the sales orders.</summary>
    public const string SalesOrderSeries = "ICSO";

    /// <summary>The series of the sales invoices.</summary>
    public const string SalesInvoiceSeries = "ICSI";

    /// <summary>The series of the purchase orders.</summary>
    public const string PurchaseOrderSeries = "ICPO";

    /// <summary>The series of the purchase invoices.</summary>
    public const string PurchaseInvoiceSeries = "ICPI";

    /// <summary>The source type of the journal entries, which name the invoice document.</summary>
    public const string JournalSource = "intercompany_invoice";

    /// <summary>The elimination of the intragroup receivable against the payable.</summary>
    public const string ReceivablePayable = "receivable_payable";

    /// <summary>The elimination of the intragroup revenue against the cost.</summary>
    public const string RevenueExpense = "revenue_expense";

    /// <summary>Gets the transaction types.</summary>
    public static IReadOnlyList<string> TransactionTypes { get; } = [Goods, "services", "recharge"];
}
