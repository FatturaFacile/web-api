// <copyright file="UpdateStockSerialCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Changes the position, status, warranty and customer of a serial number (the legacy "StockSerialController::update"); a field that is
/// not sent stays as it is.
/// </summary>
/// <param name="Id">The serial number record.</param>
public sealed record UpdateStockSerialCommand(Guid Id) : ICommand<StockSerialDto>, ITransactionalRequest, IStockSerialFields
{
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
