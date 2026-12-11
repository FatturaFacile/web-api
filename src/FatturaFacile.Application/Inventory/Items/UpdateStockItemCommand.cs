// <copyright file="UpdateStockItemCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Items;

/// <summary>
/// Changes a stock item: only the fields that are present change.
/// </summary>
/// <param name="Id">The item.</param>
public sealed record UpdateStockItemCommand(Guid Id) : ICommand<StockItemDto>, ITransactionalRequest, IStockItemFields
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
