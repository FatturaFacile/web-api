// <copyright file="DocumentFlowTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.DocumentFlow;

/// <summary>
/// The types of document a document flow can start from, and the types of its nodes.
/// </summary>
public static class DocumentFlowTypes
{
    /// <summary>
    /// A purchase requisition.
    /// </summary>
    public const string Requisition = "requisition";

    /// <summary>
    /// A request for quotation.
    /// </summary>
    public const string Rfq = "rfq";

    /// <summary>
    /// A purchase order.
    /// </summary>
    public const string PurchaseOrder = "purchase_order";

    /// <summary>
    /// A goods receipt.
    /// </summary>
    public const string GoodsReceipt = "goods_receipt";

    /// <summary>
    /// A supplier invoice.
    /// </summary>
    public const string SupplierInvoice = "supplier_invoice";

    /// <summary>
    /// A purchase return.
    /// </summary>
    public const string PurchaseReturn = "purchase_return";

    /// <summary>
    /// A framework agreement (a node type only: a flow cannot start from it).
    /// </summary>
    public const string FrameworkAgreement = "framework_agreement";

    /// <summary>
    /// Gets the types a flow can start from.
    /// </summary>
    public static IReadOnlyList<string> Entry { get; } = [Requisition, Rfq, PurchaseOrder, GoodsReceipt, SupplierInvoice, PurchaseReturn];

    /// <summary>
    /// Determines whether a flow can start from a type.
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> for an entry type.</returns>
    public static bool IsEntry(string? type) => type is not null && Entry.Contains(type, StringComparer.Ordinal);
}
