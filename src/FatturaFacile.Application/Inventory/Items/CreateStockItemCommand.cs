// <copyright file="CreateStockItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// Creates a stock item. The category, SKU, name, unit of measure and tracking type are required.
/// </summary>
public sealed record CreateStockItemCommand : ICommand<StockItemDto>, ITransactionalRequest, IStockItemFields
{
    /// <inheritdoc/>
    public Optional<Guid?> CategoryId { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Sku { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Name { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Uom { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Description { get; init; }

    /// <inheritdoc/>
    public Optional<string?> BarcodeEan13 { get; init; }

    /// <inheritdoc/>
    public Optional<string?> BarcodeCustom { get; init; }

    /// <inheritdoc/>
    public Optional<string?> TrackingType { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> StandardCost { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> MovingAverageCost { get; init; }

    /// <inheritdoc/>
    public Optional<Guid?> ProductId { get; init; }

    /// <inheritdoc/>
    public Optional<string?> PickingStrategy { get; init; }

    /// <inheritdoc/>
    public Optional<int?> ShelfLifeDays { get; init; }

    /// <inheritdoc/>
    public Optional<int?> MinRemainingShelfLifeDays { get; init; }

    /// <inheritdoc/>
    public Optional<string?> ShelfLifeTrackingMode { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> DefaultMinResidualPercent { get; init; }

    /// <inheritdoc/>
    public Optional<int?> AlertLeadDays { get; init; }

    /// <inheritdoc/>
    public Optional<string?> ExpiryBasis { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> NetWeightKg { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> VolumeM3 { get; init; }

    /// <inheritdoc/>
    public Optional<int?> UnitsPerCarton { get; init; }

    /// <inheritdoc/>
    public Optional<int?> CartonsPerPallet { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> CartonTareKg { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> PalletTareKg { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> WeightKg { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsActive { get; init; }
}
