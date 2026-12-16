// <copyright file="StepDownStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>A step of the cascade as the engine reads it.</summary>
/// <param name="StepOrder">The position of the step.</param>
/// <param name="SourceCenterId">The sending center.</param>
/// <param name="DriverType">The driver type.</param>
/// <param name="IncludeDescendants">Whether the descendants of the sender send with it.</param>
/// <param name="FixedWeights">The fixed percentages by receiver (FIXED_PERCENTAGE only).</param>
/// <param name="TargetFilter">The filter on the receivers, or null.</param>
/// <param name="DriverValues">The driver value by receiver (every other driver type).</param>
public sealed record StepDownStep(
    int StepOrder,
    Guid SourceCenterId,
    string DriverType,
    bool IncludeDescendants,
    IReadOnlyList<StepDownWeight> FixedWeights,
    StepDownTargetFilter? TargetFilter,
    IReadOnlyList<StepDownWeight> DriverValues);
