// <copyright file="InspectionResultInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ShopControl.Quality;

/// <summary>A measured value sent.</summary>
public sealed record InspectionResultInput
{
    /// <summary>Gets the characteristic.</summary>
    public Optional<Guid?> CharacteristicId { get; init; }

    /// <summary>Gets the measured value.</summary>
    public Optional<decimal?> MeasuredValue { get; init; }
}
