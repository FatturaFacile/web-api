// <copyright file="SpcSubgroup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>A subgroup as the control chart reads it.</summary>
/// <param name="SampleId">The sample.</param>
/// <param name="SampledAt">When it was measured.</param>
/// <param name="Lot">The lot.</param>
/// <param name="Mean">The mean.</param>
/// <param name="Range">The range.</param>
/// <param name="Measurements">The measurements.</param>
public sealed record SpcSubgroup(Guid SampleId, DateTime SampledAt, string? Lot, decimal Mean, decimal Range, IReadOnlyList<decimal> Measurements);
