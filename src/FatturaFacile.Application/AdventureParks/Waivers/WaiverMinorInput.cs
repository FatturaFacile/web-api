// <copyright file="WaiverMinorInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// A minor covered by the waiver, as received.
/// </summary>
/// <param name="FullName">The name.</param>
/// <param name="BirthDate">The birth date.</param>
/// <param name="HeightCm">The height in centimetres.</param>
/// <param name="WeightKg">The weight in kilograms.</param>
public sealed record WaiverMinorInput(string? FullName, DateOnly? BirthDate, decimal? HeightCm, decimal? WeightKg);
