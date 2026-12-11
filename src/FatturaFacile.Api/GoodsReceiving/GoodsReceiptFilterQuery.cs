// <copyright file="GoodsReceiptFilterQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.GoodsReceiving;

/// <summary>
/// The optional filters of the goods receipt listing, bound from the query string.
/// </summary>
public sealed class GoodsReceiptFilterQuery
{
    /// <summary>Gets or sets part of the receipt number.</summary>
    [FromQuery(Name = "receipt_number")]
    public string? ReceiptNumber { get; set; }

    /// <summary>Gets or sets part of the supplier delivery note number.</summary>
    [FromQuery(Name = "supplier_ddt_number")]
    public string? SupplierDdtNumber { get; set; }

    /// <summary>Gets or sets part of the purchase order number.</summary>
    [FromQuery(Name = "po_number")]
    public string? PoNumber { get; set; }

    /// <summary>Gets or sets the supplier to keep.</summary>
    [FromQuery(Name = "supplier_id")]
    public string? SupplierId { get; set; }

    /// <summary>Gets or sets the warehouse to keep.</summary>
    [FromQuery(Name = "warehouse_id")]
    public string? WarehouseId { get; set; }

    /// <summary>Gets or sets the status to keep.</summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>Gets or sets the package condition to keep.</summary>
    [FromQuery(Name = "package_condition")]
    public string? PackageCondition { get; set; }

    /// <summary>Gets or sets the first arrival day to keep ("yyyy-MM-dd").</summary>
    [FromQuery(Name = "arrival_from")]
    public string? ArrivalFrom { get; set; }

    /// <summary>Gets or sets the last arrival day to keep ("yyyy-MM-dd").</summary>
    [FromQuery(Name = "arrival_to")]
    public string? ArrivalTo { get; set; }
}
