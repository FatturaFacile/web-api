// <copyright file="AddCustomsTariffRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Tariffs;

/// <summary>Adds a rate to a tariff grid.</summary>
public sealed record AddCustomsTariffRateCommand : ICommand<CustomsTariffRateDto>, ITransactionalRequest
{
    /// <summary>Gets the grid.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the country of destination.</summary>
    public Optional<string?> DestinationCountry { get; init; }

    /// <summary>Gets the lowest weight in kilograms.</summary>
    public Optional<decimal?> MinWeightKg { get; init; }

    /// <summary>Gets the highest weight in kilograms.</summary>
    public Optional<decimal?> MaxWeightKg { get; init; }

    /// <summary>Gets the lowest volume in cubic metres.</summary>
    public Optional<decimal?> MinVolumeM3 { get; init; }

    /// <summary>Gets the highest volume in cubic metres.</summary>
    public Optional<decimal?> MaxVolumeM3 { get; init; }

    /// <summary>Gets the basis.</summary>
    public Optional<string?> Basis { get; init; }

    /// <summary>Gets the rate.</summary>
    public Optional<decimal?> Rate { get; init; }

    /// <summary>Gets the lowest price.</summary>
    public Optional<decimal?> MinimumCharge { get; init; }
}
