// <copyright file="SpcCharacteristicFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>The fields of an SPC characteristic.</summary>
public abstract record SpcCharacteristicFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the unit of measure.</summary>
    public Optional<string?> Unit { get; init; }

    /// <summary>Gets the lower specification limit.</summary>
    public Optional<decimal?> LowerSpecLimit { get; init; }

    /// <summary>Gets the upper specification limit.</summary>
    public Optional<decimal?> UpperSpecLimit { get; init; }

    /// <summary>Gets the target.</summary>
    public Optional<decimal?> Target { get; init; }

    /// <summary>Gets the subgroup size.</summary>
    public Optional<int?> SubgroupSize { get; init; }

    /// <summary>Gets the instrument.</summary>
    public Optional<Guid?> InstrumentId { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
