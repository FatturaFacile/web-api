// <copyright file="ICartonTypeBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// The fields the creation and the change of a carton type share.
/// </summary>
public interface ICartonTypeBody
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets the length in centimetres.</summary>
    public Optional<decimal?> LengthCm { get; }

    /// <summary>Gets the width in centimetres.</summary>
    public Optional<decimal?> WidthCm { get; }

    /// <summary>Gets the height in centimetres.</summary>
    public Optional<decimal?> HeightCm { get; }

    /// <summary>Gets the tare in kilograms.</summary>
    public Optional<decimal?> TareWeightKg { get; }

    /// <summary>Gets the maximum gross weight in kilograms.</summary>
    public Optional<decimal?> MaxWeightKg { get; }

    /// <summary>Gets the cost of one carton.</summary>
    public Optional<decimal?> UnitCost { get; }

    /// <summary>Gets a value indicating whether the carton can be used.</summary>
    public Optional<bool?> IsActive { get; }
}
