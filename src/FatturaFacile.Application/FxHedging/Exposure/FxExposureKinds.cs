// <copyright file="FxExposureKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>The kinds of position the net exposure adds up.</summary>
public static class FxExposureKinds
{
    /// <summary>A bank balance.</summary>
    public const string Bank = "bank";

    /// <summary>An open customer invoice.</summary>
    public const string Receivable = "receivable";

    /// <summary>The part of a confirmed sales order not yet invoiced.</summary>
    public const string SalesOrder = "sales_order";

    /// <summary>An open supplier invoice.</summary>
    public const string Payable = "payable";

    /// <summary>The part of an open purchase order not yet invoiced.</summary>
    public const string PurchaseOrder = "purchase_order";
}
