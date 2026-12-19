// <copyright file="FrontierEligibilityInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The facts the classification of a frontier worker rests on.</summary>
/// <param name="ResidenceCountry">The country of residence.</param>
/// <param name="WorkCanton">The Swiss canton of work.</param>
/// <param name="PermitType">The Swiss permit type.</param>
/// <param name="ReturnsDaily">Whether the worker returns home every day, when known.</param>
/// <param name="NightsAway">The nights away from home in the year.</param>
/// <param name="MunicipalityInZone">Whether the municipality of residence is in the 20 km zone, when known.</param>
/// <param name="StatusValidFrom">The day the frontier status starts.</param>
/// <param name="ContinuousSince">The day the continuous employment starts.</param>
/// <param name="EmploymentInterrupted">Whether the employment was interrupted.</param>
/// <param name="StoredRegime">The regime stored on the profile.</param>
/// <param name="TariffLetter">The withholding tariff letter.</param>
public sealed record FrontierEligibilityInput(
    string? ResidenceCountry,
    string? WorkCanton,
    string? PermitType,
    bool? ReturnsDaily,
    int NightsAway = 0,
    bool? MunicipalityInZone = null,
    DateOnly? StatusValidFrom = null,
    DateOnly? ContinuousSince = null,
    bool EmploymentInterrupted = false,
    string? StoredRegime = null,
    string? TariffLetter = null);
