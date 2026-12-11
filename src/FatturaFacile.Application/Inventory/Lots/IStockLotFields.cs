// <copyright file="IStockLotFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// The fields of a stock lot that a client can send (the legacy "StoreStockLotRequest"), shared by the creation and the change.
/// </summary>
public interface IStockLotFields
{
    /// <summary>
    /// Gets the "stock_item_id" field.
    /// </summary>
    public Optional<Guid?> StockItemId { get; }

    /// <summary>
    /// Gets the "product_id" field.
    /// </summary>
    public Optional<Guid?> ProductId { get; }

    /// <summary>
    /// Gets the "lot_number" field.
    /// </summary>
    public Optional<string?> LotNumber { get; }

    /// <summary>
    /// Gets the "lot_level" field.
    /// </summary>
    public Optional<string?> LotLevel { get; }

    /// <summary>
    /// Gets the "supplier_lot_number" field.
    /// </summary>
    public Optional<string?> SupplierLotNumber { get; }

    /// <summary>
    /// Gets the "supplier_id" field.
    /// </summary>
    public Optional<Guid?> SupplierId { get; }

    /// <summary>
    /// Gets the "manufacturing_date" field.
    /// </summary>
    public Optional<DateOnly?> ManufacturingDate { get; }

    /// <summary>
    /// Gets the "production_date" field.
    /// </summary>
    public Optional<DateOnly?> ProductionDate { get; }

    /// <summary>
    /// Gets the "expiration_date" field.
    /// </summary>
    public Optional<DateOnly?> ExpirationDate { get; }

    /// <summary>
    /// Gets the "best_before_date" field.
    /// </summary>
    public Optional<DateOnly?> BestBeforeDate { get; }

    /// <summary>
    /// Gets the "removal_alert_date" field.
    /// </summary>
    public Optional<DateOnly?> RemovalAlertDate { get; }

    /// <summary>
    /// Gets the "serial_or_sscc" field.
    /// </summary>
    public Optional<string?> SerialOrSscc { get; }

    /// <summary>
    /// Gets the "received_at" field.
    /// </summary>
    public Optional<DateOnly?> ReceivedAt { get; }

    /// <summary>
    /// Gets the "is_quarantined" field.
    /// </summary>
    public Optional<bool?> IsQuarantined { get; }

    /// <summary>
    /// Gets the "compliance_status" field.
    /// </summary>
    public Optional<string?> ComplianceStatus { get; }

    /// <summary>
    /// Gets the "block_reason" field.
    /// </summary>
    public Optional<string?> BlockReason { get; }

    /// <summary>
    /// Gets the "certification_scheme" field.
    /// </summary>
    public Optional<string?> CertificationScheme { get; }

    /// <summary>
    /// Gets the "certification_reference" field.
    /// </summary>
    public Optional<string?> CertificationReference { get; }

    /// <summary>
    /// Gets the "certification_date" field.
    /// </summary>
    public Optional<DateOnly?> CertificationDate { get; }

    /// <summary>
    /// Gets the "coa_reference" field.
    /// </summary>
    public Optional<string?> CoaReference { get; }

    /// <summary>
    /// Gets the "notes" field.
    /// </summary>
    public Optional<string?> Notes { get; }
}
