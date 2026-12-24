// <copyright file="TaxGaugeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The progress toward a threshold.</summary>
/// <param name="Volume">The volume.</param>
/// <param name="Threshold">The threshold.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Percent">Progress, at most 100.</param>
/// <param name="Exceeded">Whether exceeded.</param>
/// <param name="VoluntaryOptIn">Whether opted in.</param>
public sealed record TaxGaugeDto(
    decimal Volume,
    decimal Threshold,
    string Currency,
    decimal Percent,
    bool Exceeded,
    bool VoluntaryOptIn);
