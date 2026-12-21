// <copyright file="GelatoHaccpEvaluation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArtisanalGelato.Services;

/// <summary>
/// Result of evaluating a lot's HACCP thermal readings.
/// </summary>
/// <param name="Passed">Whether the thermal curve passed all required checks.</param>
/// <param name="Findings">The finding codes explaining any failure.</param>
/// <param name="PeakCelsius">The peak temperature recorded.</param>
/// <param name="CoolingMinutes">The elapsed minutes from the last pasteurization reading to cold chain temperature.</param>
public sealed record GelatoHaccpEvaluation(
    bool Passed,
    IReadOnlyList<string> Findings,
    decimal? PeakCelsius,
    int? CoolingMinutes);
