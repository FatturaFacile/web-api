// <copyright file="AqlSample.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Quality;

/// <summary>A single sampling plan.</summary>
/// <param name="CodeLetter">The sample size code letter.</param>
/// <param name="SampleSize">The units to check.</param>
/// <param name="Accept">The acceptance number.</param>
/// <param name="Reject">The rejection number.</param>
/// <param name="FullInspection">Whether the plan checks the whole lot.</param>
public sealed record AqlSample(string CodeLetter, int SampleSize, int Accept, int Reject, bool FullInspection);
