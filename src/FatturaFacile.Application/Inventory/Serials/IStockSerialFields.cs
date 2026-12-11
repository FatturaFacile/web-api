// <copyright file="IStockSerialFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// The fields of a serial number that a client can send (the legacy "StoreStockSerialRequest" and "UpdateStockSerialRequest"), shared by
/// the creation and the change. "stock_lot_id" is read as "lot_id" and "current_location_id" as "current_warehouse_bin_id".
/// </summary>
public interface IStockSerialFields
{
    /// <summary>
    /// Gets the "lot_id" field.
    /// </summary>
    public Optional<Guid?> LotId { get; }

    /// <summary>
    /// Gets the "status" field.
    /// </summary>
    public Optional<string?> Status { get; }

    /// <summary>
    /// Gets the "compliance_status" field.
    /// </summary>
    public Optional<string?> ComplianceStatus { get; }

    /// <summary>
    /// Gets the "current_warehouse_id" field.
    /// </summary>
    public Optional<Guid?> CurrentWarehouseId { get; }

    /// <summary>
    /// Gets the "current_warehouse_bin_id" field.
    /// </summary>
    public Optional<Guid?> CurrentWarehouseBinId { get; }

    /// <summary>
    /// Gets the "warranty_months" field.
    /// </summary>
    public Optional<int?> WarrantyMonths { get; }

    /// <summary>
    /// Gets the "warranty_start_date" field.
    /// </summary>
    public Optional<DateOnly?> WarrantyStartDate { get; }

    /// <summary>
    /// Gets the "warranty_end_date" field.
    /// </summary>
    public Optional<DateOnly?> WarrantyEndDate { get; }

    /// <summary>
    /// Gets the "warranty_terms" field.
    /// </summary>
    public Optional<string?> WarrantyTerms { get; }

    /// <summary>
    /// Gets the "customer_id" field.
    /// </summary>
    public Optional<Guid?> CustomerId { get; }

    /// <summary>
    /// Gets the "sales_ddt_id" field.
    /// </summary>
    public Optional<Guid?> SalesDdtId { get; }

    /// <summary>
    /// Gets the "invoice_id" field.
    /// </summary>
    public Optional<Guid?> InvoiceId { get; }

    /// <summary>
    /// Gets the "notes" field.
    /// </summary>
    public Optional<string?> Notes { get; }
}
