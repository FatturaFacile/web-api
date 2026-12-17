// <copyright file="SamplingPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>The sampling plan of a lot.</summary>
/// <param name="CodeLetter">The code letter.</param>
/// <param name="SampleSize">The units to check.</param>
/// <param name="Accept">The acceptance number.</param>
/// <param name="Reject">The rejection number.</param>
/// <param name="Aql">The AQL.</param>
/// <param name="InspectionLevel">The level.</param>
/// <param name="LotSize">The lot size.</param>
/// <param name="FullInspection">Whether the whole lot is checked.</param>
public sealed record SamplingPlanDto(string CodeLetter, int SampleSize, int Accept, int Reject, decimal Aql, string InspectionLevel, int LotSize, bool FullInspection);
