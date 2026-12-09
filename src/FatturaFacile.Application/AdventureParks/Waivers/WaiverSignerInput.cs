// <copyright file="WaiverSignerInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// The adult who signs the waiver, as received.
/// </summary>
/// <param name="FullName">The name.</param>
/// <param name="FiscalCode">The fiscal code.</param>
/// <param name="Phone">The phone.</param>
/// <param name="Email">The e-mail.</param>
/// <param name="BirthDate">The birth date, if given.</param>
/// <param name="HeightCm">The height in centimetres.</param>
/// <param name="WeightKg">The weight in kilograms.</param>
public sealed record WaiverSignerInput(
    string? FullName,
    string? FiscalCode,
    string? Phone,
    string? Email,
    DateOnly? BirthDate,
    decimal? HeightCm,
    decimal? WeightKg);
