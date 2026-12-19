// <copyright file="SeedTravelRatesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Travel;

/// <summary>Adds the reference per-diem and mileage rates of a jurisdiction and year that the company does not have yet.</summary>
public sealed record SeedTravelRatesCommand : ICommand<TravelSeedResultDto>, ITransactionalRequest
{
    /// <summary>Gets the jurisdiction (IT or CH).</summary>
    public string? Jurisdiction { get; init; }

    /// <summary>Gets the year.</summary>
    public int? Year { get; init; }
}
