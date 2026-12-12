// <copyright file="CreateCartonTypeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// Creates a carton type ("POST /api/v1/wms/packing/carton-types").
/// </summary>
public sealed record CreateCartonTypeCommand : ICommand<CartonTypeDto>, ITransactionalRequest, ICartonTypeBody
{
    /// <summary>Gets the code, unique in the company.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the length in centimetres.</summary>
    public Optional<decimal?> LengthCm { get; init; }

    /// <summary>Gets the width in centimetres.</summary>
    public Optional<decimal?> WidthCm { get; init; }

    /// <summary>Gets the height in centimetres.</summary>
    public Optional<decimal?> HeightCm { get; init; }

    /// <summary>Gets the tare in kilograms.</summary>
    public Optional<decimal?> TareWeightKg { get; init; }

    /// <summary>Gets the maximum gross weight in kilograms.</summary>
    public Optional<decimal?> MaxWeightKg { get; init; }

    /// <summary>Gets the cost of one carton.</summary>
    public Optional<decimal?> UnitCost { get; init; }

    /// <summary>Gets a value indicating whether the carton can be used; true when not sent.</summary>
    public Optional<bool?> IsActive { get; init; }
}
