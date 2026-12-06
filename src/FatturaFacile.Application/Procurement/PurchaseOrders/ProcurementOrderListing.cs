// <copyright file="ProcurementOrderListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// The columns the grid protocol may filter, sort and group the procurement purchase orders by.
/// </summary>
public static class ProcurementOrderListing
{
    /// <summary>
    /// Gets the column whitelist.
    /// </summary>
    public static GridColumnMap<PurchaseOrder> Columns { get; } = new GridColumnMap<PurchaseOrder>()
        .Add("id", o => o.Id)
        .Add("po_number", o => o.PoNumber ?? o.OrderNumber)
        .Add("supplier_id", o => o.SupplierId)
        .Add("status", o => o.Status)
        .Add("order_type", o => o.OrderType)
        .Add("order_date", o => o.Date)
        .Add("expected_delivery_date", o => o.ExpectedDeliveryDate)
        .Add("currency", o => o.Currency)
        .Add("total_amount", o => (double)o.TotalAmount)
        .Add("is_locked", o => o.IsLocked)
        .Add("supplier_contract_id", o => o.SupplierContractId)
        .Add("cost_center_id", o => o.CostCenterId)
        .Add("project_id", o => o.ProjectId)
        .Add("created_at", o => o.CreatedAt);
}
