// <copyright file="UpdateWarehouseBinCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Bins;

/// <summary>
/// Changes the supplied fields of a bin: type, limits, blocking, position, size and storage rules.
/// </summary>
/// <param name="Id">The bin.</param>
public sealed record UpdateWarehouseBinCommand(Guid Id) : ICommand<BinDescriptionDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the bin type.
    /// </summary>
    public Optional<string?> BinType { get; init; }

    /// <summary>
    /// Gets the maximum quantity (more than 0), or null for no limit.
    /// </summary>
    public Optional<decimal?> MaxQuantity { get; init; }

    /// <summary>
    /// Gets the maximum weight in kilograms (more than 0), or null for no limit.
    /// </summary>
    public Optional<decimal?> MaxWeightKg { get; init; }

    /// <summary>
    /// Gets the maximum volume in cubic metres (more than 0), or null for no limit.
    /// </summary>
    public Optional<decimal?> MaxVolumeCbm { get; init; }

    /// <summary>
    /// Gets a value indicating whether the bin is blocked.
    /// </summary>
    public Optional<bool?> IsLocked { get; init; }

    /// <summary>
    /// Gets the position in the pick route (0 or more).
    /// </summary>
    public Optional<int?> PickSequence { get; init; }

    /// <summary>
    /// Gets the reason the bin is blocked (at most 255 characters).
    /// </summary>
    public Optional<string?> BlockReason { get; init; }

    /// <summary>
    /// Gets the x coordinate.
    /// </summary>
    public Optional<decimal?> CoordX { get; init; }

    /// <summary>
    /// Gets the y coordinate.
    /// </summary>
    public Optional<decimal?> CoordY { get; init; }

    /// <summary>
    /// Gets the z coordinate.
    /// </summary>
    public Optional<decimal?> CoordZ { get; init; }

    /// <summary>
    /// Gets the length in centimetres (more than 0).
    /// </summary>
    public Optional<decimal?> LengthCm { get; init; }

    /// <summary>
    /// Gets the width in centimetres (more than 0).
    /// </summary>
    public Optional<decimal?> WidthCm { get; init; }

    /// <summary>
    /// Gets the height in centimetres (more than 0).
    /// </summary>
    public Optional<decimal?> HeightCm { get; init; }

    /// <summary>
    /// Gets a value indicating whether the bin may hold several SKUs.
    /// </summary>
    public Optional<bool?> AllowMixedSkus { get; init; }

    /// <summary>
    /// Gets a value indicating whether the bin may hold several lots.
    /// </summary>
    public Optional<bool?> AllowMixedLots { get; init; }

    /// <summary>
    /// Gets the storage type.
    /// </summary>
    public Optional<string?> StorageType { get; init; }

    /// <summary>
    /// Gets the lowest storage temperature in degrees Celsius (-80 to 80).
    /// </summary>
    public Optional<decimal?> MinTempC { get; init; }

    /// <summary>
    /// Gets the highest storage temperature in degrees Celsius (-80 to 80).
    /// </summary>
    public Optional<decimal?> MaxTempC { get; init; }

    /// <summary>
    /// Gets a value indicating whether hazardous goods may be stored.
    /// </summary>
    public Optional<bool?> IsHazmatAllowed { get; init; }

    /// <summary>
    /// Gets the velocity class "A", "B" or "C".
    /// </summary>
    public Optional<string?> AbcVelocityClass { get; init; }

    /// <summary>
    /// Gets the maximum number of handling units (1 to 1000).
    /// </summary>
    public Optional<int?> MaxHandlingUnits { get; init; }
}
