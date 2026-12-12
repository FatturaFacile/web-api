// <copyright file="CreateLoadUnitCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.LoadUnits;

/// <summary>
/// Creates an empty load unit with its license plate number and SSCC ("POST /api/v1/wms/load-units").
/// </summary>
public sealed record CreateLoadUnitCommand : ICommand<LoadUnitDto>, ITransactionalRequest
{
    /// <summary>Gets the warehouse.</summary>
    public Optional<Guid?> WarehouseId { get; init; }

    /// <summary>Gets the bin the unit stands in.</summary>
    public Optional<Guid?> BinId { get; init; }

    /// <summary>Gets the container type.</summary>
    public Optional<string?> ContainerType { get; init; }

    /// <summary>Gets the license plate number; one is allocated when it is empty.</summary>
    public Optional<string?> Lpn { get; init; }

    /// <summary>Gets the weight (kg) of the empty container; the standard tare of the type when empty.</summary>
    public Optional<decimal?> TareWeightKg { get; init; }

    /// <summary>Gets the most (kg) the loaded unit may weigh.</summary>
    public Optional<decimal?> MaxWeightKg { get; init; }

    /// <summary>Gets the length (cm).</summary>
    public Optional<decimal?> LengthCm { get; init; }

    /// <summary>Gets the width (cm).</summary>
    public Optional<decimal?> WidthCm { get; init; }

    /// <summary>Gets the height (cm).</summary>
    public Optional<decimal?> HeightCm { get; init; }

    /// <summary>Gets a value indicating whether the unit holds hazardous goods.</summary>
    public Optional<bool?> IsHazmat { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
