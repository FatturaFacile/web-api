// <copyright file="BulkGenerateWarehouseLocationsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Generates the layout of one zone in a single transaction: aisles A01.., racks R01.., shelves S01.. and bins B01.. (the legacy
/// "LocationTopologyController::bulk"). A bin is stored as "shelf-bin" ("S01-B01") in its rack. An owner or admin only; at most 5000 bins.
/// </summary>
/// <param name="WarehouseId">The warehouse.</param>
public sealed record BulkGenerateWarehouseLocationsCommand(Guid WarehouseId) : ICommand<BulkLocationsResultDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the code of the zone (created when missing).
    /// </summary>
    public Optional<string?> ZoneCode { get; init; }

    /// <summary>
    /// Gets the name of the zone when it is created.
    /// </summary>
    public Optional<string?> ZoneName { get; init; }

    /// <summary>
    /// Gets the type of the zone when it is created (default "storage").
    /// </summary>
    public Optional<string?> ZoneType { get; init; }

    /// <summary>
    /// Gets the number of aisles.
    /// </summary>
    public Optional<int?> Aisles { get; init; }

    /// <summary>
    /// Gets the number of racks per aisle.
    /// </summary>
    public Optional<int?> Racks { get; init; }

    /// <summary>
    /// Gets the number of shelves per rack.
    /// </summary>
    public Optional<int?> Shelves { get; init; }

    /// <summary>
    /// Gets the number of bins per shelf.
    /// </summary>
    public Optional<int?> Bins { get; init; }

    /// <summary>
    /// Gets the maximum weight of every bin in kilograms.
    /// </summary>
    public Optional<decimal?> MaxWeightKg { get; init; }

    /// <summary>
    /// Gets the maximum volume of every bin in cubic metres.
    /// </summary>
    public Optional<decimal?> MaxVolumeCbm { get; init; }

    /// <summary>
    /// Gets the maximum quantity of every bin.
    /// </summary>
    public Optional<decimal?> MaxQuantity { get; init; }

    /// <summary>
    /// Gets the length of every bin in centimetres.
    /// </summary>
    public Optional<decimal?> LengthCm { get; init; }

    /// <summary>
    /// Gets the width of every bin in centimetres.
    /// </summary>
    public Optional<decimal?> WidthCm { get; init; }

    /// <summary>
    /// Gets the height of every bin in centimetres.
    /// </summary>
    public Optional<decimal?> HeightCm { get; init; }

    /// <summary>
    /// Gets the distance between two aisles or racks in metres (default 2).
    /// </summary>
    public Optional<decimal?> Spacing { get; init; }

    /// <summary>
    /// Gets the storage type of every bin.
    /// </summary>
    public Optional<string?> StorageType { get; init; }

    /// <summary>
    /// Gets the lowest storage temperature of every bin.
    /// </summary>
    public Optional<decimal?> MinTempC { get; init; }

    /// <summary>
    /// Gets the highest storage temperature of every bin.
    /// </summary>
    public Optional<decimal?> MaxTempC { get; init; }

    /// <summary>
    /// Gets a value indicating whether hazardous goods may be stored in the bins.
    /// </summary>
    public Optional<bool?> IsHazmatAllowed { get; init; }

    /// <summary>
    /// Gets the velocity class of every bin.
    /// </summary>
    public Optional<string?> AbcVelocityClass { get; init; }

    /// <summary>
    /// Gets the maximum number of handling units of every bin.
    /// </summary>
    public Optional<int?> MaxHandlingUnits { get; init; }
}
