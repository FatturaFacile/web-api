// <copyright file="CreateStockSerialCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Records a serial number of an item (the legacy "StockSerialController::store").
/// </summary>
public sealed record CreateStockSerialCommand : ICommand<StockSerialDto>, ITransactionalRequest, IStockSerialFields
{
    /// <summary>
    /// Gets the item (required).
    /// </summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>
    /// Gets the serial number text (required, at most 120 characters, unique per item).
    /// </summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>
    /// Gets the purchase date.
    /// </summary>
    public Optional<DateOnly?> PurchaseDate { get; init; }

    /// <summary>
    /// Gets the purchase value (not negative).
    /// </summary>
    public Optional<decimal?> PurchaseValue { get; init; }

    /// <summary>
    /// Gets the three-letter currency of the purchase value.
    /// </summary>
    public Optional<string?> PurchaseCurrency { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> LotId { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Status { get; init; }

    /// <inheritdoc/>
    public Optional<string?> ComplianceStatus { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> CurrentWarehouseId { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> CurrentWarehouseBinId { get; init; }

    /// <inheritdoc/>
    public Optional<int?> WarrantyMonths { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> WarrantyStartDate { get; init; }

    /// <inheritdoc/>
    public Optional<DateOnly?> WarrantyEndDate { get; init; }

    /// <inheritdoc/>
    public Optional<string?> WarrantyTerms { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> CustomerId { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> SalesDdtId { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> InvoiceId { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Notes { get; init; }
}
