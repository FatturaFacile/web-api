// <copyright file="UpdateStockLotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Changes a stock lot: only the fields that are sent change, and the item of a lot never changes.
/// </summary>
/// <param name="Id">The lot.</param>
public sealed record UpdateStockLotCommand(Guid Id) : ICommand<StockLotDto>, ITransactionalRequest, IStockLotFields
{
    /// <summary>
    /// Gets the "stock_item_id" field.
    /// </summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>
    /// Gets the "product_id" field.
    /// </summary>
    public Optional<Guid?> ProductId { get; init; }

    /// <summary>
    /// Gets the "lot_number" field.
    /// </summary>
    public Optional<string?> LotNumber { get; init; }

    /// <summary>
    /// Gets the "lot_level" field.
    /// </summary>
    public Optional<string?> LotLevel { get; init; }

    /// <summary>
    /// Gets the "supplier_lot_number" field.
    /// </summary>
    public Optional<string?> SupplierLotNumber { get; init; }

    /// <summary>
    /// Gets the "supplier_id" field.
    /// </summary>
    public Optional<Guid?> SupplierId { get; init; }

    /// <summary>
    /// Gets the "manufacturing_date" field.
    /// </summary>
    public Optional<DateOnly?> ManufacturingDate { get; init; }

    /// <summary>
    /// Gets the "production_date" field.
    /// </summary>
    public Optional<DateOnly?> ProductionDate { get; init; }

    /// <summary>
    /// Gets the "expiration_date" field.
    /// </summary>
    public Optional<DateOnly?> ExpirationDate { get; init; }

    /// <summary>
    /// Gets the "best_before_date" field.
    /// </summary>
    public Optional<DateOnly?> BestBeforeDate { get; init; }

    /// <summary>
    /// Gets the "removal_alert_date" field.
    /// </summary>
    public Optional<DateOnly?> RemovalAlertDate { get; init; }

    /// <summary>
    /// Gets the "serial_or_sscc" field.
    /// </summary>
    public Optional<string?> SerialOrSscc { get; init; }

    /// <summary>
    /// Gets the "received_at" field.
    /// </summary>
    public Optional<DateOnly?> ReceivedAt { get; init; }

    /// <summary>
    /// Gets the "is_quarantined" field.
    /// </summary>
    public Optional<bool?> IsQuarantined { get; init; }

    /// <summary>
    /// Gets the "compliance_status" field.
    /// </summary>
    public Optional<string?> ComplianceStatus { get; init; }

    /// <summary>
    /// Gets the "block_reason" field.
    /// </summary>
    public Optional<string?> BlockReason { get; init; }

    /// <summary>
    /// Gets the "certification_scheme" field.
    /// </summary>
    public Optional<string?> CertificationScheme { get; init; }

    /// <summary>
    /// Gets the "certification_reference" field.
    /// </summary>
    public Optional<string?> CertificationReference { get; init; }

    /// <summary>
    /// Gets the "certification_date" field.
    /// </summary>
    public Optional<DateOnly?> CertificationDate { get; init; }

    /// <summary>
    /// Gets the "coa_reference" field.
    /// </summary>
    public Optional<string?> CoaReference { get; init; }

    /// <summary>
    /// Gets the "notes" field.
    /// </summary>
    public Optional<string?> Notes { get; init; }
}
