// <copyright file="LeadTimeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The lead time dto.</summary>
/// <param name="MeanDays">The mean days.</param>
/// <param name="StdDevDays">The std dev days.</param>
/// <param name="SampleSize">The sample size.</param>
/// <param name="Source">The source.</param>
/// <param name="Samples">The samples.</param>
public sealed record LeadTimeDto(double MeanDays, double StdDevDays, int SampleSize, string Source, IReadOnlyList<LeadTimeSampleDto> Samples);
