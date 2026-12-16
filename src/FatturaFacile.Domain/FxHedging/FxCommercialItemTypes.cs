// <copyright file="FxCommercialItemTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The commercial items a contract can be allocated to (Laravel "CommercialItemType").</summary>
public static class FxCommercialItemTypes
{
    /// <summary>A customer invoice.</summary>
    public const string CustomerInvoice = "customer_invoice";

    /// <summary>A supplier invoice.</summary>
    public const string SupplierInvoice = "supplier_invoice";

    /// <summary>A sales order.</summary>
    public const string SalesOrder = "sales_order";

    /// <summary>A purchase order.</summary>
    public const string PurchaseOrder = "purchase_order";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [CustomerInvoice, SupplierInvoice, SalesOrder, PurchaseOrder];
}
